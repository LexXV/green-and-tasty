resource "aws_s3_bucket" "app" {
  for_each = {
    catalog  = "restaurant-backend-dev-images-${var.account_id}"
    profile  = "restaurant-backend-dev-profile-images-${var.account_id}"
    swagger  = "restaurant-backend-dev-swagger-ui-${var.account_id}"
    frontend = "restaurant-frontend-${var.account_id}"
  }

  bucket = each.value
}

resource "aws_s3_bucket_server_side_encryption_configuration" "app" {
  for_each = aws_s3_bucket.app
  bucket   = each.value.id

  rule {
    apply_server_side_encryption_by_default {
      sse_algorithm = "AES256"
    }
  }
}

resource "aws_s3_bucket_public_access_block" "app" {
  for_each = aws_s3_bucket.app
  bucket   = each.value.id

  block_public_acls       = true
  ignore_public_acls      = true
  block_public_policy     = !contains(["catalog", "swagger"], each.key)
  restrict_public_buckets = !contains(["catalog", "swagger"], each.key)
}

resource "aws_s3_bucket_policy" "catalog" {
  bucket     = aws_s3_bucket.app["catalog"].id
  depends_on = [aws_s3_bucket_public_access_block.app["catalog"]]

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = "*"
      Action    = "s3:GetObject"
      Resource = [
        "${aws_s3_bucket.app["catalog"].arn}/assets/img/dishes/*",
        "${aws_s3_bucket.app["catalog"].arn}/assets/img/locations/*",
      ]
    }]
  })
}

resource "aws_s3_bucket_website_configuration" "swagger" {
  bucket = aws_s3_bucket.app["swagger"].id

  index_document {
    suffix = "index.html"
  }

  error_document {
    key = "error.html"
  }
}

resource "aws_s3_bucket_policy" "swagger" {
  bucket     = aws_s3_bucket.app["swagger"].id
  depends_on = [aws_s3_bucket_public_access_block.app["swagger"]]

  policy = jsonencode({
    Version = "2012-10-17"
    Statement = [{
      Effect    = "Allow"
      Principal = "*"
      Action    = "s3:GetObject"
      Resource  = "${aws_s3_bucket.app["swagger"].arn}/*"
    }]
  })
}
