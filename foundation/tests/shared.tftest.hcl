# Local contract for the Terraform root. The AWS provider is mocked for every
# run. Override only computed attributes used by a plan-time consumer.
mock_provider "aws" {
  override_during = plan
}

variables {
  aws_region = "us-west-2"
  account_id = "000000000000"
}

override_resource {
  target          = aws_cognito_user_pool.restaurant
  override_during = plan
  values          = { id = "us-west-2_example" }
}

override_resource {
  target          = aws_cognito_user_pool_client.api
  override_during = plan
  values          = { id = "client123" }
}

override_resource {
  target          = aws_s3_bucket.app["catalog"]
  override_during = plan
  values = {
    id  = "restaurant-backend-dev-images-000000000000"
    arn = "arn:aws:s3:::restaurant-backend-dev-images-000000000000"
  }
}

override_resource {
  target          = aws_s3_bucket.app["profile"]
  override_during = plan
  values = {
    id  = "restaurant-backend-dev-profile-images-000000000000"
    arn = "arn:aws:s3:::restaurant-backend-dev-profile-images-000000000000"
  }
}

override_resource {
  target          = aws_s3_bucket.app["swagger"]
  override_during = plan
  values = {
    id  = "restaurant-backend-dev-swagger-ui-000000000000"
    arn = "arn:aws:s3:::restaurant-backend-dev-swagger-ui-000000000000"
  }
}

override_resource {
  target          = aws_s3_bucket.app["frontend"]
  override_during = plan
  values = {
    id                          = "restaurant-frontend-000000000000"
    arn                         = "arn:aws:s3:::restaurant-frontend-000000000000"
    bucket_regional_domain_name = "restaurant-frontend-000000000000.s3.us-west-2.amazonaws.com"
  }
}

override_resource {
  target          = aws_cloudfront_origin_access_control.frontend
  override_during = plan
  values          = { id = "EORIGIN123" }
}

override_resource {
  target          = aws_cloudfront_distribution.frontend
  override_during = plan
  values = {
    id          = "EDISTRIBUTION456"
    domain_name = "d123example.cloudfront.net"
    arn         = "arn:aws:cloudfront::000000000000:distribution/EDISTRIBUTION456"
  }
}

override_resource {
  target          = aws_sqs_queue.dlq
  override_during = plan
  values          = { arn = "arn:aws:sqs:us-west-2:000000000000:restaurant-reports-queue-dlq" }
}

override_resource {
  target          = aws_iam_role.scheduler
  override_during = plan
  values          = { arn = "arn:aws:iam::000000000000:role/event-bridge-role" }
}

override_resource {
  target          = aws_iam_policy.scheduler
  override_during = plan
  values          = { arn = "arn:aws:iam::000000000000:policy/event-bridge-policy" }
}

run "identity" {
  command = plan

  assert {
    condition = (
      aws_cognito_user_pool.restaurant.name == "restaurant-backend-user-pool" &&
      toset(aws_cognito_user_pool.restaurant.username_attributes) == toset(["email"]) &&
      alltrue([for config in aws_cognito_user_pool.restaurant.admin_create_user_config :
        !config.allow_admin_create_user_only
      ]) &&
      aws_cognito_user_pool.restaurant.deletion_protection == "INACTIVE" &&
      length(aws_cognito_user_pool.restaurant.password_policy) == 1 &&
      alltrue([for rule in aws_cognito_user_pool.restaurant.password_policy :
        rule.minimum_length >= 8 && rule.require_uppercase && rule.require_lowercase &&
        rule.require_numbers && rule.require_symbols && rule.temporary_password_validity_days == 7
      ]) &&
      { for mechanism in one(aws_cognito_user_pool.restaurant.account_recovery_setting).recovery_mechanism :
        tostring(mechanism.priority) => mechanism.name
      } == { "1" = "verified_email", "2" = "verified_phone_number" }
    )
    error_message = "CLOUD-TF-POOL requires self-registration by email, the password and recovery policy, and inactive deletion protection."
  }

  assert {
    condition = (
      aws_cognito_user_pool_client.api.name == "restaurant-backend-api-client" &&
      aws_cognito_user_pool_client.api.user_pool_id == aws_cognito_user_pool.restaurant.id &&
      !aws_cognito_user_pool_client.api.generate_secret &&
      contains(aws_cognito_user_pool_client.api.explicit_auth_flows, "ALLOW_USER_PASSWORD_AUTH") &&
      aws_cognito_user_pool_client.api.enable_token_revocation &&
      aws_cognito_user_pool_client.api.refresh_token_validity == 30 &&
      alltrue([for units in aws_cognito_user_pool_client.api.token_validity_units : units.refresh_token == "days"]) &&
      aws_cognito_user_pool_client.api.auth_session_validity == 3 &&
      (try(length(aws_cognito_user_pool_client.api.write_attributes), 0) == 0 ||
        alltrue([for name in ["email", "given_name", "family_name"] :
          try(contains(aws_cognito_user_pool_client.api.write_attributes, name), false)
        ])
      )
    )
    error_message = "CLOUD-TF-CLIENT requires a secretless pool client, writable sign-up attributes, password auth, revocation and the agreed lifetimes."
  }
}

run "storage" {
  command = plan

  assert {
    condition = (
      toset(keys(aws_s3_bucket.app)) == toset(["catalog", "profile", "swagger", "frontend"]) &&
      aws_s3_bucket.app["catalog"].bucket == "restaurant-backend-dev-images-000000000000" &&
      aws_s3_bucket.app["profile"].bucket == "restaurant-backend-dev-profile-images-000000000000" &&
      aws_s3_bucket.app["swagger"].bucket == "restaurant-backend-dev-swagger-ui-000000000000" &&
      aws_s3_bucket.app["frontend"].bucket == "restaurant-frontend-000000000000" &&
      alltrue([for key, bucket in aws_s3_bucket.app :
        aws_s3_bucket_server_side_encryption_configuration.app[key].bucket == bucket.bucket &&
        one(one(aws_s3_bucket_server_side_encryption_configuration.app[key].rule).apply_server_side_encryption_by_default).sse_algorithm == "AES256" &&
        aws_s3_bucket_public_access_block.app[key].bucket == bucket.bucket
      ])
    )
    error_message = "CLOUD-TF-BUCKETS requires the four account-scoped names, each bound to its own AES256 and public access controls."
  }

  # Evaluate all grants. Checking one matching grant could overlook a second
  # statement allowing sibling keys, public writes or an IP restriction.
  assert {
    condition = (
      aws_s3_bucket_policy.catalog.bucket == aws_s3_bucket.app["catalog"].bucket &&
      !aws_s3_bucket_public_access_block.app["catalog"].block_public_policy &&
      !aws_s3_bucket_public_access_block.app["catalog"].restrict_public_buckets &&
      alltrue([for s in jsondecode(aws_s3_bucket_policy.catalog.policy).Statement :
        s.Effect == "Allow" && toset(flatten([try(s.Principal.AWS, s.Principal)])) == toset(["*"]) &&
        toset(flatten([s.Action])) == toset(["s3:GetObject"]) &&
        length(setsubtract(toset(keys(s)), toset(["Sid", "Effect", "Principal", "Action", "Resource"]))) == 0
      ]) &&
      contains(flatten([for s in jsondecode(aws_s3_bucket_policy.catalog.policy).Statement : s.Resource]),
      "arn:aws:s3:::restaurant-backend-dev-images-000000000000/assets/img/dishes/*")
    )
    error_message = "CLOUD-TF-CATALOG-DISHES requires public, unconditional GetObject for dish images and no public writes."
  }

  assert {
    condition = (
      toset(flatten([for s in jsondecode(aws_s3_bucket_policy.catalog.policy).Statement : s.Resource])) == toset([
        "arn:aws:s3:::restaurant-backend-dev-images-000000000000/assets/img/dishes/*",
        "arn:aws:s3:::restaurant-backend-dev-images-000000000000/assets/img/locations/*",
      ])
    )
    error_message = "CLOUD-TF-CATALOG-LOCATIONS requires location images, with no sibling prefixes or broader grants."
  }

  assert {
    condition = (
      aws_s3_bucket_public_access_block.app["profile"].block_public_acls &&
      aws_s3_bucket_public_access_block.app["profile"].ignore_public_acls &&
      aws_s3_bucket_public_access_block.app["profile"].block_public_policy &&
      aws_s3_bucket_public_access_block.app["profile"].restrict_public_buckets
    )
    error_message = "CLOUD-TF-PROFILE requires all four protections on private profile images."
  }

  assert {
    condition = (
      aws_s3_bucket_website_configuration.swagger.bucket == aws_s3_bucket.app["swagger"].bucket &&
      one(aws_s3_bucket_website_configuration.swagger.index_document).suffix == "index.html" &&
      one(aws_s3_bucket_website_configuration.swagger.error_document).key == "error.html" &&
      aws_s3_bucket_policy.swagger.bucket == aws_s3_bucket.app["swagger"].bucket &&
      !aws_s3_bucket_public_access_block.app["swagger"].block_public_policy &&
      !aws_s3_bucket_public_access_block.app["swagger"].restrict_public_buckets &&
      length(jsondecode(aws_s3_bucket_policy.swagger.policy).Statement) > 0 &&
      alltrue([for s in jsondecode(aws_s3_bucket_policy.swagger.policy).Statement :
        s.Effect == "Allow" && toset(flatten([try(s.Principal.AWS, s.Principal)])) == toset(["*"]) &&
        toset(flatten([s.Action])) == toset(["s3:GetObject"]) &&
        toset(flatten([s.Resource])) == toset(["arn:aws:s3:::restaurant-backend-dev-swagger-ui-000000000000/*"]) &&
        length(setsubtract(toset(keys(s)), toset(["Sid", "Effect", "Principal", "Action", "Resource"]))) == 0
      ])
    )
    error_message = "CLOUD-TF-SWAGGER requires the public read-only Swagger website with index.html and error.html."
  }

  assert {
    condition = (
      aws_s3_bucket_public_access_block.app["frontend"].block_public_acls &&
      aws_s3_bucket_public_access_block.app["frontend"].ignore_public_acls &&
      aws_s3_bucket_public_access_block.app["frontend"].block_public_policy &&
      aws_s3_bucket_public_access_block.app["frontend"].restrict_public_buckets &&
      aws_s3_bucket_website_configuration.swagger.bucket != aws_s3_bucket.app["frontend"].bucket
    )
    error_message = "CLOUD-TF-FRONTEND requires a private browser bucket with anonymous direct reads blocked."
  }
}

run "browser_delivery" {
  command = plan

  assert {
    condition = (
      aws_cloudfront_origin_access_control.frontend.origin_access_control_origin_type == "s3" &&
      aws_cloudfront_origin_access_control.frontend.signing_behavior == "always" &&
      aws_cloudfront_origin_access_control.frontend.signing_protocol == "sigv4" &&
      one(aws_cloudfront_distribution.frontend.origin).domain_name == aws_s3_bucket.app["frontend"].bucket_regional_domain_name &&
      one(aws_cloudfront_distribution.frontend.origin).origin_access_control_id == aws_cloudfront_origin_access_control.frontend.id &&
      aws_s3_bucket_policy.frontend.bucket == aws_s3_bucket.app["frontend"].bucket &&
      length(jsondecode(aws_s3_bucket_policy.frontend.policy).Statement) == 1 &&
      alltrue([for s in jsondecode(aws_s3_bucket_policy.frontend.policy).Statement :
        s.Effect == "Allow" && s.Principal == { Service = "cloudfront.amazonaws.com" } &&
        toset(flatten([s.Action])) == toset(["s3:GetObject"]) &&
        toset(flatten([s.Resource])) == toset(["arn:aws:s3:::restaurant-frontend-000000000000/*"]) &&
        s.Condition == { StringEquals = { "AWS:SourceArn" = aws_cloudfront_distribution.frontend.arn } } &&
        length(setsubtract(toset(keys(s)), toset(["Sid", "Effect", "Principal", "Action", "Resource", "Condition"]))) == 0
      ])
    )
    error_message = "CLOUD-TF-OAC requires a signed regional S3 origin and reads scoped to this distribution only."
  }

  assert {
    condition = (
      aws_cloudfront_distribution.frontend.enabled &&
      aws_cloudfront_distribution.frontend.price_class == "PriceClass_100" &&
      one(aws_cloudfront_distribution.frontend.viewer_certificate).cloudfront_default_certificate &&
      length(aws_cloudfront_distribution.frontend.default_cache_behavior) == 1 &&
      alltrue([for behavior in concat(
        aws_cloudfront_distribution.frontend.default_cache_behavior,
        aws_cloudfront_distribution.frontend.ordered_cache_behavior
        ) : try(
        behavior.target_origin_id == one(aws_cloudfront_distribution.frontend.origin).origin_id &&
        behavior.viewer_protocol_policy == "redirect-to-https" && behavior.compress &&
        toset(behavior.cached_methods) == toset(["GET", "HEAD"]) &&
        !one(behavior.forwarded_values).query_string &&
        one(one(behavior.forwarded_values).cookies).forward == "none",
        false
        )
      ])
    )
    error_message = "CLOUD-TF-CDN requires HTTPS redirects, compression, GET/HEAD caching without cookies or query strings, default TLS and PriceClass_100."
  }

  assert {
    condition     = aws_cloudfront_distribution.frontend.default_root_object == "index.html"
    error_message = "CLOUD-TF-ROOT must serve the browser index at /."
  }

  assert {
    condition = length([for response in aws_cloudfront_distribution.frontend.custom_error_response :
      response if response.error_code == 403 && response.response_code == 200 && response.response_page_path == "/index.html"
    ]) == 1
    error_message = "CLOUD-TF-FALLBACK-403 must return /index.html with status 200 for a forbidden origin path."
  }

  assert {
    condition = length([for response in aws_cloudfront_distribution.frontend.custom_error_response :
      response if response.error_code == 404 && response.response_code == 200 && response.response_page_path == "/index.html"
    ]) == 1
    error_message = "CLOUD-TF-FALLBACK-404 must return /index.html with status 200 for a missing origin path."
  }
}

run "queues" {
  command = plan

  assert {
    condition = (
      aws_sqs_queue.reports.name == "restaurant-reports-queue" &&
      !aws_sqs_queue.reports.fifo_queue && aws_sqs_queue.reports.sqs_managed_sse_enabled &&
      aws_sqs_queue.reports.max_message_size == 1024 &&
      aws_sqs_queue.reports.delay_seconds == 0 && aws_sqs_queue.reports.receive_wait_time_seconds == 0 &&
      aws_sqs_queue.reports.message_retention_seconds == 345600 &&
      aws_sqs_queue.reports.visibility_timeout_seconds == 600
    )
    error_message = "CLOUD-TF-QUEUE requires the standard encrypted source, 1024 bytes, no delays, four days of retention and 600 seconds of visibility."
  }

  assert {
    condition = (
      aws_sqs_queue.dlq.name == "restaurant-reports-queue-dlq" &&
      !aws_sqs_queue.dlq.fifo_queue && aws_sqs_queue.dlq.sqs_managed_sse_enabled &&
      aws_sqs_queue.dlq.message_retention_seconds == 1209600
    )
    error_message = "CLOUD-TF-DLQ requires the encrypted standard dead-letter queue and fourteen days of retention."
  }

  assert {
    condition = (
      jsondecode(aws_sqs_queue.reports.redrive_policy).deadLetterTargetArn == aws_sqs_queue.dlq.arn &&
      jsondecode(aws_sqs_queue.reports.redrive_policy).maxReceiveCount == 3
    )
    error_message = "CLOUD-TF-REDRIVE must identify the DLQ and set numeric maxReceiveCount to 3."
  }
}

run "friday_schedule_default" {
  command = plan

  assert {
    condition = (
      aws_scheduler_schedule.weekly.name == "weekly-reports-schedule" &&
      aws_scheduler_schedule.weekly.group_name == "default" &&
      aws_scheduler_schedule.weekly.schedule_expression == "cron(0 8 ? * FRI *)" &&
      aws_scheduler_schedule.weekly.schedule_expression_timezone == "UTC" &&
      one(aws_scheduler_schedule.weekly.flexible_time_window).mode == "OFF" &&
      one(one(aws_scheduler_schedule.weekly.target).retry_policy).maximum_retry_attempts == 3 &&
      one(one(aws_scheduler_schedule.weekly.target).retry_policy).maximum_event_age_in_seconds == 3600
    )
    error_message = "CLOUD-TF-SCHEDULE requires Friday 08:00 UTC, no flexible window, three retries and one hour maximum age."
  }

  assert {
    condition     = aws_scheduler_schedule.weekly.state == "DISABLED"
    error_message = "CLOUD-TF-SCHEDULE-OFF requires a disabled schedule when weekly_reports_enabled is omitted."
  }

  assert {
    condition = (
      one(aws_scheduler_schedule.weekly.target).arn == "arn:aws:lambda:us-west-2:000000000000:function:report-sender" &&
      one(aws_scheduler_schedule.weekly.target).role_arn == aws_iam_role.scheduler.arn
    )
    error_message = "CLOUD-TF-TARGET must use the execution role and the unqualified report-sender ARN."
  }

  assert {
    condition = (
      aws_iam_role.scheduler.name == "event-bridge-role" &&
      length(jsondecode(aws_iam_role.scheduler.assume_role_policy).Statement) == 1 &&
      alltrue([for s in jsondecode(aws_iam_role.scheduler.assume_role_policy).Statement :
        s.Effect == "Allow" && s.Principal == { Service = "scheduler.amazonaws.com" } &&
        toset(flatten([s.Action])) == toset(["sts:AssumeRole"])
      ]) &&
      aws_iam_policy.scheduler.name == "event-bridge-policy" &&
      length(jsondecode(aws_iam_policy.scheduler.policy).Statement) == 1 &&
      alltrue([for s in jsondecode(aws_iam_policy.scheduler.policy).Statement :
        s.Effect == "Allow" && toset(flatten([s.Action])) == toset(["lambda:InvokeFunction"]) &&
        toset(flatten([s.Resource])) == toset(["arn:aws:lambda:us-west-2:000000000000:function:report-sender"])
      ]) &&
      aws_iam_role_policy_attachment.scheduler.role == aws_iam_role.scheduler.name &&
      aws_iam_role_policy_attachment.scheduler.policy_arn == aws_iam_policy.scheduler.arn
    )
    error_message = "CLOUD-TF-INVOKE requires Scheduler trust and the attached policy granting only unqualified report-sender invocation."
  }
}

run "friday_schedule_false" {
  command = plan
  variables {
    weekly_reports_enabled = false
  }
  assert {
    condition     = aws_scheduler_schedule.weekly.state == "DISABLED"
    error_message = "CLOUD-TF-SCHEDULE-OFF must remain disabled for explicit false."
  }
}

run "friday_schedule_enabled" {
  command = plan
  variables {
    weekly_reports_enabled = true
  }
  assert {
    condition     = aws_scheduler_schedule.weekly.state == "ENABLED"
    error_message = "CLOUD-TF-SCHEDULE-ON must enable delivery only in this synthetic plan."
  }

  assert {
    condition = (
      aws_scheduler_schedule.weekly.name == "weekly-reports-schedule" &&
      aws_scheduler_schedule.weekly.group_name == "default" &&
      aws_scheduler_schedule.weekly.schedule_expression == "cron(0 8 ? * FRI *)" &&
      aws_scheduler_schedule.weekly.schedule_expression_timezone == "UTC" &&
      one(aws_scheduler_schedule.weekly.flexible_time_window).mode == "OFF" &&
      one(one(aws_scheduler_schedule.weekly.target).retry_policy).maximum_retry_attempts == 3 &&
      one(one(aws_scheduler_schedule.weekly.target).retry_policy).maximum_event_age_in_seconds == 3600
    )
    error_message = "CLOUD-TF-SCHEDULE must retain Friday 08:00 UTC, no flexible window, three retries and one hour maximum age when enabled."
  }

  assert {
    condition = (
      one(aws_scheduler_schedule.weekly.target).arn == "arn:aws:lambda:us-west-2:000000000000:function:report-sender" &&
      one(aws_scheduler_schedule.weekly.target).role_arn == aws_iam_role.scheduler.arn
    )
    error_message = "CLOUD-TF-TARGET must use the execution role and unqualified report-sender ARN when enabled."
  }

  assert {
    condition = (
      aws_iam_role.scheduler.name == "event-bridge-role" &&
      length(jsondecode(aws_iam_role.scheduler.assume_role_policy).Statement) == 1 &&
      alltrue([for s in jsondecode(aws_iam_role.scheduler.assume_role_policy).Statement :
        s.Effect == "Allow" && s.Principal == { Service = "scheduler.amazonaws.com" } &&
        toset(flatten([s.Action])) == toset(["sts:AssumeRole"])
      ]) &&
      aws_iam_policy.scheduler.name == "event-bridge-policy" &&
      length(jsondecode(aws_iam_policy.scheduler.policy).Statement) == 1 &&
      alltrue([for s in jsondecode(aws_iam_policy.scheduler.policy).Statement :
        s.Effect == "Allow" && toset(flatten([s.Action])) == toset(["lambda:InvokeFunction"]) &&
        toset(flatten([s.Resource])) == toset(["arn:aws:lambda:us-west-2:000000000000:function:report-sender"])
      ]) &&
      aws_iam_role_policy_attachment.scheduler.role == aws_iam_role.scheduler.name &&
      aws_iam_role_policy_attachment.scheduler.policy_arn == aws_iam_policy.scheduler.arn
    )
    error_message = "CLOUD-TF-INVOKE requires Scheduler trust and the attached unqualified sender grant when enabled."
  }
}

# Change both inputs to distinguish derived names and ARNs from the original
# fixture literals. Compare only configured values, independent of mock IDs.
run "derived_bindings" {
  command = plan

  variables {
    account_id = "111111111111"
    aws_region = "eu-west-1"
  }

  assert {
    condition = { for key, bucket in aws_s3_bucket.app : key => bucket.bucket } == {
      catalog  = "restaurant-backend-dev-images-111111111111"
      profile  = "restaurant-backend-dev-profile-images-111111111111"
      swagger  = "restaurant-backend-dev-swagger-ui-111111111111"
      frontend = "restaurant-frontend-111111111111"
    }
    error_message = "CLOUD-TF-BUCKETS must derive all four configured names from the account ID."
  }

  assert {
    condition     = one(aws_scheduler_schedule.weekly.target).arn == "arn:aws:lambda:eu-west-1:111111111111:function:report-sender"
    error_message = "CLOUD-TF-TARGET must derive the unqualified sender ARN from both inputs."
  }

  assert {
    condition = (
      length(jsondecode(aws_iam_policy.scheduler.policy).Statement) == 1 &&
      alltrue([for s in jsondecode(aws_iam_policy.scheduler.policy).Statement :
        s.Effect == "Allow" && toset(flatten([s.Action])) == toset(["lambda:InvokeFunction"]) &&
        toset(flatten([s.Resource])) == toset(["arn:aws:lambda:eu-west-1:111111111111:function:report-sender"])
      ])
    )
    error_message = "CLOUD-TF-INVOKE must grant invocation only on the unqualified sender in the selected region and account."
  }
}

run "handoff" {
  command = plan

  assert {
    condition     = output.pool_id == aws_cognito_user_pool.restaurant.id && output.pool_id == "us-west-2_example"
    error_message = "CLOUD-TF-OUT-POOL must supply the gateway, API and sender pool ID."
  }

  assert {
    condition     = output.client_id == aws_cognito_user_pool_client.api.id && output.client_id == "client123"
    error_message = "CLOUD-TF-OUT-CLIENT must supply the API client ID."
  }

  assert {
    condition     = output.catalog_bucket == aws_s3_bucket.app["catalog"].bucket
    error_message = "CLOUD-TF-OUT-CATALOG must supply the public image bucket name."
  }

  assert {
    condition     = output.profile_bucket == aws_s3_bucket.app["profile"].bucket
    error_message = "CLOUD-TF-OUT-PROFILE must supply the private profile bucket name."
  }

  assert {
    condition     = output.swagger_bucket == aws_s3_bucket.app["swagger"].bucket
    error_message = "CLOUD-TF-OUT-SWAGGER must supply the Swagger publisher destination."
  }

  assert {
    condition     = output.frontend_bucket == aws_s3_bucket.app["frontend"].bucket
    error_message = "CLOUD-TF-OUT-FRONTEND must supply the browser publisher destination."
  }

  assert {
    condition = (
      output.cloudfront_distribution_domain_name == aws_cloudfront_distribution.frontend.domain_name &&
      output.cloudfront_distribution_domain_name == "d123example.cloudfront.net"
    )
    error_message = "CLOUD-TF-OUT-CDN-DOMAIN must supply the browser hostname."
  }

  assert {
    condition = (
      output.cloudfront_distribution_id == aws_cloudfront_distribution.frontend.id &&
      output.cloudfront_distribution_id == "EDISTRIBUTION456"
    )
    error_message = "CLOUD-TF-OUT-CDN-ID must supply the distribution ID used for the deployment wait and invalidation."
  }
}
