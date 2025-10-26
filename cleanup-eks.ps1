Param(
  [string]$Region = "eu-west-1",
  [string]$StackName = "notes-eks-stack"
)


if ([string]::IsNullOrWhiteSpace($Region)) {
  if (-not [string]::IsNullOrWhiteSpace($env:AWS_REGION)) {
    $Region = $env:AWS_REGION
  } elseif (-not [string]::IsNullOrWhiteSpace($env:AWS_DEFAULT_REGION)) {
    $Region = $env:AWS_DEFAULT_REGION
  } else {
    $Region = "eu-west-1"
  }
}

if ([string]::IsNullOrWhiteSpace($StackName)) {
  $StackName = "notes-eks-stack"
}

Write-Host "This will delete CloudFormation stack '$StackName' in $Region (EKS, NodeGroup, VPC)." -ForegroundColor Yellow
$confirm = Read-Host "Type DELETE to confirm"
if ($confirm -ne "DELETE") {
  Write-Host "Aborted." -ForegroundColor Red
  exit 1
}

aws cloudformation delete-stack --stack-name $StackName --region $Region
if ($LASTEXITCODE -ne 0) { throw "delete-stack failed." }

Write-Host "Waiting for stack deletion..." -ForegroundColor Yellow
aws cloudformation wait stack-delete-complete --stack-name $StackName --region $Region
if ($LASTEXITCODE -ne 0) {
  Write-Host "Deletion wait failed. Showing recent FAILED events:" -ForegroundColor Red
  aws cloudformation describe-stack-events --stack-name $StackName --region $Region `
    --query "reverse(sort_by(StackEvents,&Timestamp))[?contains(ResourceStatus,'FAILED')].[Timestamp,LogicalResourceId,ResourceType,ResourceStatusReason]" `
    --output table
  exit 1
}

Write-Host "Stack deleted." -ForegroundColor Green
