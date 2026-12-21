@description('Short prefix used in resource names')
@minLength(2)
@maxLength(10)
param prefix string = 'spendlens'

param location string = resourceGroup().location

@allowed([
  'Standard_LRS'
  'Standard_GRS'
])
param skuName string = 'Standard_LRS'

var storageName = take(toLower('st${prefix}${uniqueString(resourceGroup().id)}'), 24)

resource sa 'Microsoft.Storage/storageAccounts@2023-05-01' = {
  name: storageName
  location: location
  sku: { name: skuName }
  kind: 'StorageV2'
  properties: { allowBlobPublicAccess: false }
}

output storageAccountName string = sa.name
output blobEndpoint string = sa.properties.primaryEndpoints.blob
