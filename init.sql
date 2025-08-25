-- Script de inicialização do banco de dados PostgreSQL
-- Criação de schemas e configurações iniciais

-- Criar extensões necessárias
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";
CREATE EXTENSION IF NOT EXISTS "pgcrypto";

-- Criar schema para o core-fiscal
CREATE SCHEMA IF NOT EXISTS fiscal;

-- Criar schema para o backend principal
CREATE SCHEMA IF NOT EXISTS agro;

-- Comentários
COMMENT ON SCHEMA fiscal IS 'Schema para funcionalidades fiscais (NFe, NFCe, etc.)';
COMMENT ON SCHEMA agro IS 'Schema principal para gestão agrícola';

-- Configurações de timezone
SET timezone = 'America/Sao_Paulo';

