output "pool_id" {
  value = aws_cognito_user_pool.restaurant.id
}

output "client_id" {
  value = aws_cognito_user_pool_client.api.id
}

output "catalog_bucket" {
  value = aws_s3_bucket.app["catalog"].bucket
}

output "profile_bucket" {
  value = aws_s3_bucket.app["profile"].bucket
}

output "swagger_bucket" {
  value = aws_s3_bucket.app["swagger"].bucket
}

output "frontend_bucket" {
  value = aws_s3_bucket.app["frontend"].bucket
}

output "cloudfront_distribution_domain_name" {
  value = aws_cloudfront_distribution.frontend.domain_name
}

output "cloudfront_distribution_id" {
  value = aws_cloudfront_distribution.frontend.id
}
