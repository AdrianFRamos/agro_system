# Sistema agro - Gestão Agrícola Completa

## 📋 Visão Geral

Este projeto é um sistema completo de gestão agrícola inspirado no agro, desenvolvido com uma arquitetura de microsserviços moderna usando Docker. O sistema inclui:

- **Frontend**: Vue.js 3 com interface inspirada no agro
- **Backend**: Node.js/TypeScript com Express e TypeORM
- **Core-Fiscal**: C# .NET 8 com Entity Framework (simulando ZeusDFe)
- **Banco de Dados**: PostgreSQL
- **Orquestração**: Docker

## 🏗️ Arquitetura

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   Frontend      │    │    Backend      │    │  Core-Fiscal    │
│   Vue.js :3000  │───▶│ TypeScript :3001│───▶│   C# .NET :5000 │
└─────────────────┘    └─────────────────┘    └─────────────────┘
                                │                        │
                                ▼                        ▼
                       ┌─────────────────────────────────────┐
                       │        PostgreSQL :5432             │
                       │     Schemas: agro, fiscal          │
                       └─────────────────────────────────────┘
```

## 🚀 Como Executar

### Pré-requisitos
- Docker
- Docker Compose (opcional)

### Execução Manual com Docker

1. **Iniciar PostgreSQL**
```bash
docker run -d --name agro_postgres \
  -e POSTGRES_DB=agro_system \
  -e POSTGRES_USER=agro_user \
  -e POSTGRES_PASSWORD=agro_pass \
  -p 5432:5432 postgres:15
```

2. **Iniciar Core-Fiscal**
```bash
docker run -d --name agro_core_fiscal \
  --link agro_postgres:postgres \
  -e ConnectionStrings__DefaultConnection="Host=postgres;Database=agro_system;Username=agro_user;Password=agro_pass;Port=5432" \
  -p 5000:5000 core-fiscal-image
```

3. **Iniciar Backend**
```bash
docker run -d --name agro_backend \
  --link agro_postgres:postgres \
  --link agro_core_fiscal:core-fiscal \
  -e DATABASE_URL="postgresql://agro_user:agro_pass@postgres:5432/agro_system" \
  -e CORE_FISCAL_URL="http://core-fiscal:5000" \
  -p 3001:3001 backend-image
```

4. **Iniciar Frontend**
```bash
docker run -d --name agro_frontend \
  --link agro_backend:backend \
  -e VITE_API_URL="http://localhost:3001" \
  -p 3000:3000 frontend-image
```

### Acessar o Sistema
- **Frontend**: http://localhost:3000
- **Backend API**: http://localhost:3001
- **Core-Fiscal API**: http://localhost:5000

## 📊 Funcionalidades

### Frontend (Vue.js)
- ✅ Dashboard com estatísticas
- ✅ Navegação inspirada no agro
- ✅ Interface responsiva
- ✅ Componentes reutilizáveis

### Backend (TypeScript)
- ✅ API RESTful para gestão agrícola
- ✅ Autenticação JWT
- ✅ CRUD de Fazendas, Áreas, Safras e Atividades
- ✅ Integração com PostgreSQL via TypeORM
- ✅ CORS habilitado

### Core-Fiscal (C# .NET)
- ✅ API para NFe e NFCe
- ✅ Simulação de funcionalidades do ZeusDFe
- ✅ Geração automática de chaves de acesso
- ✅ Status de autorização simulado
- ✅ Entity Framework com PostgreSQL

## 🗄️ Estrutura do Banco de Dados

### Schema `agro` (Backend)
- **User**: Usuários do sistema
- **Farm**: Fazendas
- **Area**: Áreas das fazendas
- **Harvest**: Safras
- **HarvestArea**: Relacionamento safra-área
- **Activity**: Atividades das safras

### Schema `fiscal` (Core-Fiscal)
- **NFes**: Notas Fiscais Eletrônicas
- **ItemNFes**: Itens das NFe
- **NFCes**: Notas Fiscais de Consumidor Eletrônicas

## 🔧 APIs Disponíveis

### Backend APIs (Port 3001)
```
GET    /health                     - Health check
POST   /api/auth/register          - Registro de usuário
POST   /api/auth/login             - Login
GET    /api/farms                  - Listar fazendas
POST   /api/farms                  - Criar fazenda
GET    /api/farms/:id/areas        - Listar áreas
POST   /api/farms/:id/areas        - Criar área
GET    /api/farms/:id/harvests     - Listar safras
POST   /api/farms/:id/harvests     - Criar safra
```

### Core-Fiscal APIs (Port 5000)
```
GET    /health                     - Health check
GET    /api/NFe                    - Listar NFe
POST   /api/NFe                    - Criar NFe
GET    /api/NFe/:id                - Consultar NFe
POST   /api/NFe/:id/autorizar      - Autorizar NFe
POST   /api/NFe/:id/cancelar       - Cancelar NFe
GET    /api/NFCe                   - Listar NFCe
POST   /api/NFCe                   - Criar NFCe
```

## 🧪 Testes

### Testar Core-Fiscal
```bash
# Listar NFe
curl -X GET http://localhost:5000/api/NFe

# Criar NFe
curl -X POST http://localhost:5000/api/NFe \
  -H "Content-Type: application/json" \
  -d '{
    "serie": "001",
    "dataEmissao": "2025-08-19T15:30:00",
    "valorTotal": 1500.00,
    "emitenteCnpj": "12345678000195",
    "emitenteRazaoSocial": "Empresa Teste LTDA",
    "destinatarioCpfCnpj": "98765432000187",
    "destinatarioNome": "Cliente Teste LTDA",
    "naturezaOperacao": "Venda de mercadoria",
    "cfop": "5102"
  }'
```

### Testar Backend
```bash
# Health check
curl -X GET http://localhost:3001/health

# Listar fazendas
curl -X GET http://localhost:3001/api/farms
```

## 🛠️ Desenvolvimento

### Estrutura de Arquivos
```
agro_system/
├── docker-compose.yml          # Orquestração (opcional)
├── init.sql                    # Inicialização do banco
├── core-fiscal/               # Microsserviço C# .NET
│   ├── Dockerfile
│   └── CoreFiscal.Api/
│       ├── Controllers/
│       ├── Models/
│       ├── Data/
│       └── Program.cs
├── backend/                   # Microsserviço TypeScript
│   ├── Dockerfile
│   ├── package.json
│   └── src/
│       ├── entities/
│       ├── routes/
│       ├── data-source.ts
│       └── app.ts
└── frontend/                  # Interface Vue.js
    ├── Dockerfile
    ├── package.json
    └── src/
        ├── components/
        ├── views/
        ├── router/
        └── main.ts
```

## 🔄 Status dos Serviços

✅ **PostgreSQL**: Funcionando na porta 5432  
✅ **Core-Fiscal**: Funcionando na porta 5000  
✅ **Backend**: Funcionando na porta 3001  
✅ **Frontend**: Funcionando na porta 3000  

## 📝 Notas Técnicas

- O Core-Fiscal simula as funcionalidades do ZeusDFe para demonstração
- As migrações do Entity Framework são aplicadas automaticamente na inicialização
- O sistema usa autenticação JWT mockada para testes
- Todas as APIs têm CORS habilitado para desenvolvimento
- O frontend consome as APIs do backend via HTTP

## 🚀 Próximos Passos

Para uma implementação completa em produção, considere:

1. **Integração Real com ZeusDFe**: Substituir a simulação pela biblioteca real
2. **Autenticação Completa**: Implementar JWT real com refresh tokens
3. **Validações**: Adicionar validações robustas em todos os endpoints
4. **Testes Automatizados**: Implementar testes unitários e de integração
5. **Monitoramento**: Adicionar logs estruturados e métricas
6. **SSL/HTTPS**: Configurar certificados para produção
7. **CI/CD**: Implementar pipeline de deploy automatizado

## 📄 Licença

Este projeto é uma demonstração técnica baseada no sistema agro para fins educacionais.

