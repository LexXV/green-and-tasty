resource "aws_sqs_queue" "dlq" {
  name                      = "restaurant-reports-queue-dlq"
  fifo_queue                = false
  sqs_managed_sse_enabled   = true
  message_retention_seconds = 1209600
}

resource "aws_sqs_queue" "reports" {
  name                       = "restaurant-reports-queue"
  fifo_queue                 = false
  sqs_managed_sse_enabled    = true
  max_message_size           = 1024
  delay_seconds              = 0
  receive_wait_time_seconds  = 0
  message_retention_seconds  = 345600
  visibility_timeout_seconds = 600

  redrive_policy = jsonencode({
    deadLetterTargetArn = aws_sqs_queue.dlq.arn
    maxReceiveCount     = 3
  })
}
