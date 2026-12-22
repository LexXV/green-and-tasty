locals {
  # Syndicate deploys the function after the foundation is in place.
  report_sender_arn = "arn:aws:lambda:${var.aws_region}:${var.account_id}:function:report-sender"
}

resource "aws_iam_role" "scheduler" {
  name = "event-bridge-role"

  assume_role_policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = { Service = "scheduler.amazonaws.com" }
      Action    = "sts:AssumeRole"
    }]
  })
}

resource "aws_iam_policy" "scheduler" {
  name = "event-bridge-policy"

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect   = "Allow"
      Action   = "lambda:InvokeFunction"
      Resource = local.report_sender_arn
    }]
  })
}

resource "aws_iam_role_policy_attachment" "scheduler" {
  role       = aws_iam_role.scheduler.name
  policy_arn = aws_iam_policy.scheduler.arn
}

resource "aws_scheduler_schedule" "weekly" {
  name                         = "weekly-reports-schedule"
  group_name                   = "default"
  schedule_expression          = "cron(0 8 ? * FRI *)"
  schedule_expression_timezone = "UTC"
  state                        = var.weekly_reports_enabled ? "ENABLED" : "DISABLED"
  depends_on                   = [aws_iam_role_policy_attachment.scheduler]

  flexible_time_window {
    mode = "OFF"
  }

  target {
    arn      = local.report_sender_arn
    role_arn = aws_iam_role.scheduler.arn

    retry_policy {
      maximum_retry_attempts       = 3
      maximum_event_age_in_seconds = 3600
    }
  }
}
