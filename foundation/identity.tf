resource "aws_cognito_user_pool" "restaurant" {
  name                = "restaurant-backend-user-pool"
  username_attributes = ["email"]
  deletion_protection = "INACTIVE"

  admin_create_user_config {
    allow_admin_create_user_only = false
  }

  password_policy {
    minimum_length                   = 8
    require_uppercase                = true
    require_lowercase                = true
    require_numbers                  = true
    require_symbols                  = true
    temporary_password_validity_days = 7
  }

  account_recovery_setting {
    recovery_mechanism {
      name     = "verified_email"
      priority = 1
    }

    recovery_mechanism {
      name     = "verified_phone_number"
      priority = 2
    }
  }
}

resource "aws_cognito_user_pool_client" "api" {
  name                    = "restaurant-backend-api-client"
  user_pool_id            = aws_cognito_user_pool.restaurant.id
  generate_secret         = false
  write_attributes        = ["email", "given_name", "family_name"]
  explicit_auth_flows     = ["ALLOW_USER_PASSWORD_AUTH"]
  enable_token_revocation = true
  refresh_token_validity  = 30
  auth_session_validity   = 3

  token_validity_units {
    refresh_token = "days"
  }
}
