Param(
  [string]$Region = "eu-west-1",
  [string]$StackName = "notes-eks-stack",
  [string]$TemplateFile = "eks-cluster.yaml",
  [string]$ClusterName = "notes-eks",
  [string]$K8sVersion = "1.29",
  [string]$NodeInstanceType = "t3.small",
  [int]$NodeDesiredSize = 2,
  [int]$NodeMinSize = 2,
  [int]$NodeMaxSize = 3
)

Write-Host "Validating template..." -ForegroundColor Cyan
aws cloudformation validate-template --template-body file://$TemplateFile --region $Region | Out-Null

Write-Host "Deploying CloudFormation stack: $StackName in $Region..." -ForegroundColor Cyan
aws cloudformation deploy `
  --stack-name $StackName `
  --template-file $TemplateFile `
  --capabilities CAPABILITY_NAMED_IAM `
  --region $Region `
  --parameter-overrides `
    ClusterName=$ClusterName `
    K8sVersion=$K8sVersion `
    NodeInstanceType=$NodeInstanceType `
    NodeDesiredSize=$NodeDesiredSize `
    NodeMinSize=$NodeMinSize `
    NodeMaxSize=$NodeMaxSize

if ($LASTEXITCODE -ne 0) { throw "CloudFormation deploy failed." }

Write-Host "Waiting for stack to complete (create/update)..." -ForegroundColor Yellow
aws cloudformation wait stack-create-complete --stack-name $StackName --region $Region
if ($LASTEXITCODE -ne 0) {
  aws cloudformation wait stack-update-complete --stack-name $StackName --region $Region
}

Write-Host "Updating kubeconfig..." -ForegroundColor Cyan
aws eks update-kubeconfig --region $Region --name $ClusterName --alias $ClusterName
kubectl config use-context $ClusterName
kubectl get nodes
