# Changelog

Todas as alterações notáveis deste projeto serão documentadas neste arquivo.

## Índice

- [API](#api)
  - [5.1.0](#510---2026-11-30)
  - [5.0.0](#500---2025-12-03)
  - [4.3.0](#430---2025-09-30)
  - [4.2.0](#420---2025-09-29)
  - [4.1.0](#410---2025-08-24)
  - [4.0.0](#400---2025-08-20)
  - [3.0.0](#300---2025-08-18)
  - [2.1.1](#211---2025-08-08)
  - [2.1.0](#210---2025-08-01)
  - [2.0.0](#200---2025-07-31)
  - [1.0.0](#100---2025-07-31)
- [Worker](#worker)
  - [2.1.0](#210---2026-11-30)
  - [2.0.0](#200---2025-12-03)
  - [1.1.0](#110---2025-09-30)
  - [1.0.0](#100---2025-09-29)

## API

### [5.1.0] - 2026-11-30

- Upgraded the API and shared projects to .NET 10 and updated framework and package dependencies.
- Refactored Kafka integration to use Silverback broker clients, with JSON producers, acknowledgements, and retry configuration.
- Updated Swagger and OpenAPI integration for the newer Swashbuckle version.
- Updated the API container to .NET 10 Alpine Extra and configured the São Paulo timezone and Brazilian Portuguese locale.
- Added a Kafka health check and configured the API and Worker to wait for the broker to become healthy.
- Expanded the README with solution architecture, features, local services, and configuration guidance.

### [5.0.0] - 2025-12-03

- Removed RabbitMQ service from docker-compose and added Kafka and Kafka UI services.
- Updated application to use Kafka for messaging instead of RabbitMQ.
- Created Kafka client configuration extensions and endpoints configurator.
- Implemented Kafka setup.
- Updated dependencies to the latest versions for various packages.
- Refactored message handling to use Silverback for Kafka messaging.

### [4.3.0] - 2025-09-30

- Removed unnecessary project reference to Worker in Api project.
- Cleaned up InjectorConfig by removing unused email sender services.
- Deleted DiagnosticsConfig as it was no longer needed.
- Updated connection strings in appsettings for both Development and Production environments.
- Modified ResendConfirmationEmail and ForgotPassword features to use 'Name' instead of 'UserName'.
- Added Dockerfile for facilitate containerization.

### [4.2.0] - 2025-09-29

- Updated RegisterUserHandler to include user name and creation date.
- Modified RegisterUserMessage to include user name.
- Introduced RegisterUserRequest for handling registration data.
- Updated RegisterUserResponse to include user name.
- Adjusted UserDomain to store user creation date and name.
- Removed PersonalIdentifier from UserDomain and database mapping.
- Adjusted initial database migration for user and role tables.
- Added configuration setup for application settings.

### [4.1.0] - 2025-08-24

- Refactor authentication and configuration setup;
- Enhance error handling and telemetry integration

### [4.0.0] - 2025-08-20

- Created Worker project to handle email notifications for user actions.
- Implemented consumers for Forgot Password, Register User, and Resend Confirmation emails.
- Added email sending functionality using SMTP with EmailSender service.
- Introduced EmailTemplateRenderer and EmailTemplateRendererBuilder for rendering email templates.
- Updated Api project to include new Worker project references and configurations.
- Enhanced application configuration for messaging settings.
- Updated application dependencies to support new features and improvements.

### [3.0.0] - 2025-08-18

- Implemented ConfirmMultiFactorTelemetry to track code validation and user status.
- Added DisableMultiFactorTelemetry for tracking the disabling of two-factor authentication.
- Created EnableMultiFactorTelemetry to log enabling of two-factor authentication.
- Developed GenerateQrCodeTelemetry to monitor QR code generation events.
- Introduced GetStatusTelemetry to track the status of two-factor authentication for users.
- Added ForgotPasswordTelemetry to log events related to password reset requests.
- Implemented ResetPasswordTelemetry to track password reset actions.
- Created CreateRoleTelemetry to log role creation and failure events.
- Added DeleteRoleTelemetry to monitor role deletion actions.
- Developed GetRoleByNameTelemetry to track retrieval of roles by name.
- Introduced GetRolesTelemetry to log retrieval of all roles.
- Implemented GetUserInfoTelemetry to track user information retrieval.
- Added ManageUserInfoTelemetry to log user information updates.
- Created RegisterUserTelemetry to monitor user registration events.
- Updated AppDbContextFactory to support environment-specific configuration.

### [2.1.1] - 2025-08-08

- Atualizados os comandos **DisableMultiFactor** e **EnableMultiFactor** para retornarem resultados detalhados.
- Aprimorados os endpoints **DisableMultiFactor** e **EnableMultiFactor** com melhor tratamento de respostas e documentação OpenAPI.
- Modificados o comando e o endpoint **GenerateQrCode** para retornarem respostas estruturadas.
- Refinados o comando e o endpoint **GetStatus** para retornarem resultados booleanos para o status de MFA.
- Ajustados o comando e o endpoint **ForgotPassword** para fornecerem respostas do tipo string.
- Revisados o comando e o endpoint **ResetPassword** para simplificar a lógica e as respostas de redefinição de senha.
- Criados o comando e o endpoint **CreateRole** para retornarem respostas estruturadas de criação de função (role).
- Implementados o comando e o endpoint **DeleteRole** para lidarem com exclusão de função (role) com respostas detalhadas.
- Aprimorados os endpoints **GetRoleByName** e **GetRoles** para retornarem dados específicos de funções (roles).
- Atualizados os endpoints **UserInfo** para retornarem informações estruturadas do usuário.
- Refatorados o comando e o endpoint **RegisterUser** para retornarem detalhes do registro de usuário.
- Introduzidas classes de resposta para gerenciamento de funções (roles) e usuários, a fim de padronizar as respostas da API.

### [2.1.0] - 2025-08-01

Segue a tradução do texto:

- Atualizados os arquivos **launchSettings.json** e **appsettings** para garantir consistência e clareza.
- Modificado o **Application.csproj** para incluir os pacotes necessários do **Entity Framework Core** para operações com banco de dados.
- Introduzido o **AppDbContextFactory** para criação de contexto de banco de dados em tempo de design.
- Criado o **UserDomainMapping** e ajustados os mapeamentos existentes para usar **UserDomain** em vez de **IdentityUser**.
- Adicionados arquivos de migração inicial para criação do esquema do banco de dados.
- Garantido que todos os mapeamentos estejam configurados corretamente para a nova entidade **UserDomain**.

### [2.0.0] - 2025-07-31

-

### [1.0.0] - 2025-07-31

- Configuração inicial da integração com ASP.NET Identity
- Adicionada funcionalidade de registro e login de usuários
- Implementada autorização baseada em papéis
- Adicionados recursos de redefinição de senha e confirmação de e-mail
- Melhorias no tratamento de erros e validação

## Worker

### [2.1.0] - 2026-11-30

- Upgraded the Worker and shared projects to .NET 10 and updated framework and package dependencies.
- Replaced the Kafka endpoints configurator with Silverback broker-client configuration.
- Added consumer retry handling and routing of failed messages to Kafka error topics.
- Updated the Worker runtime stage to .NET 10 Alpine Extra and configured the São Paulo timezone and Brazilian Portuguese locale.

### [2.0.0] - 2025-12-03

- Removed RabbitMQ service from docker-compose and added Kafka and Kafka UI services.
- Updated application to use Kafka for messaging instead of RabbitMQ.
- Created Kafka client configuration extensions and endpoints configurator.
- Implemented Kafka setup.
- Updated dependencies to the latest versions for various packages.
- Refactored message handling to use Silverback for Kafka messaging.

### [1.1.0] - 2025-09-30

- Updated connection strings in appsettings for both Development and Production environments.
- Updated HTML templates for email confirmations and password resets to improve styling and content.
- Enhanced telemetry integration in Worker project, adding telemetry for ForgotPassword, ResetPassword, ResendConfirmation, and RegisterUser processes.
- Introduced OpenTelemetry for better logging and monitoring.
- Added Dockerfile for facilitate containerization.

### [1.0.0] - 2025-09-29

- Implemented email consumers for user registration, password reset, and email confirmation.
- Removed obsolete email models and updated email templates to reflect new user data.
- Configured application startup for dependency injection and messaging setup.
- Added configuration setup for application settings.

---

> Este changelog segue o padrão do [Keep a Changelog](https://keepachangelog.com/pt-BR/1.0.0/) e adere ao [Versionamento Semântico](https://semver.org/lang/pt-BR/).
