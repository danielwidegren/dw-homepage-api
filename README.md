## Requirements
* dotnet 10

## Update dotnet (Linux)
`sudo apt update`
`sudo apt install dotnet-sdk-10.0`

## Start dev server
`dotnet run`

## Check for outdated packages
`dotnet list package --outdated`

## Rebuild packages
`dotnet restore`

## CORS
Allowed origins are set via a string set in dotnet secrets for development and in Azure environment variables for deployed version. Multiple addresses should be separated by a comma.
* `dotnet user-secrets set "AllowedOrigins" "<secret value>"` - stores the secret (origins string in this case).

## Azure
https://portal.azure.com/#home

### Logs
Logs, including output for Console.WriteLine etc., can be read via App Service then Monitoring > Log stream.

### Blob storage
Blob storage called "music1" via the "music" storage account.

#### System user for production
A system assigned managed identity is activated via Azure, via App Service and then Settings > Identity.

The requied access role to read the audio file blobs is "Storage Blob Data Reader" for the "music" Storage account.

#### Connection string for development
The blob storage connection string is available in Azure via Storage account > Security + networking > Access keys.

#### Development environment blob storage and communication services secret
## dotnet user-secrets
* `dotnet user-secrets init` - generates id for user secrets in project.
* `dotnet user-secrets set "BlobConnectionString" "<secret value>"` - stores the secret (connection string in this case).

### Email sending
Emails are sent via Azure Commmunication Services (retiring in 2028).

#### Domain for sender
The sender of the email is a domain setup in Azure.

#### Environment variables for production
Environment variables for email connection string, sender address and recipient are added in the App Service for this API in Azure. Go to the App Service then Settings > Environment variables.
* ACS_CONNECTION_STRING
* ACS_EMAIL_SENDER_ADDRESS
* ACS_EMAIL_RECIPIENT

#### Development communication services secrets
* `dotnet user-secrets set "CommunicationConnectionString" "<secret value>"` - stores the secret (connection string in this case).
* `dotnet user-secrets set "EmailSenderAddress" "<secret value>"` - stores the secret (email address in this case).
* `dotnet user-secrets set "EmailRecipient" "<secret value>"` - stores the secret (email address in this case).

## SSH
### Lägga till nyckel (i powershell)
1. ssh-keygen -t ed25519 -C "your_email@example.com"
2. `Start-Service ssh-agent`.
  * Vid fel, testa `Get-Service ssh`. Om den står som Stopped, kör först `Set-Service -Name ssh-agent -StartupType Automatic`, sen Start-Service kommandot igen.
3. `ssh-add ~/.ssh/id_ed25519`.
  * Om det inte funkar, kör exakt path, `ssh-add C:\Users\$env:USERNAME\.ssh\id_ed25519`.
4. `Get-Content ~/.ssh/id_ed25519.pub`. Kopiera och lägg in i Github.

## Deploy to Azure (via VS Code extension)
1. Run `dotnet restore`.
1. Under AppServices, right-click danielwidegren and click 'Deploy to Web App'. 