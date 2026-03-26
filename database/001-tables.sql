USE financas;
GO

/* ============================================================
   TABELA: USUÁRIOS
   ============================================================ */
CREATE TABLE dbo.tb_usuarios (
    usuario_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    usuario_uuid UNIQUEIDENTIFIER NOT NULL,
    usuario_nome VARCHAR(100) NOT NULL,    
    usuario_email VARCHAR(100) NOT NULL,
    usuario_senha VARCHAR(100) NOT NULL,
    usuario_saldo_cadastro DECIMAL(18,2) NOT NULL,
    usuario_foto_perfil [varchar](100) NULL,
    usuario_data_cadastro DATETIME NOT NULL DEFAULT GETDATE(),
    usuario_ativo BIT NOT NULL
);
GO


/* ============================================================
   TABELA: CATEGORIAS
   ============================================================ */
CREATE TABLE dbo.tb_categorias (
    categoria_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    categoria_uuid UNIQUEIDENTIFIER NOT NULL,
    categoria_nome NVARCHAR(100) NOT NULL,
    categoria_tipo CHAR(1) NOT NULL, -- E = entrada, S = saída,
    categoria_icone VARCHAR(50) NULL,
    categoria_pai_id INT NULL,
    usuario_id INT NOT NULL,
    CONSTRAINT FK_categorias_usuario FOREIGN KEY (usuario_id) REFERENCES dbo.tb_usuarios (usuario_id),
    CONSTRAINT FK_categorias_pai FOREIGN KEY (categoria_pai_id) REFERENCES dbo.tb_categorias (categoria_id)    
);
GO


/* ============================================================
   TABELA: TRANSAÇÕES
   ============================================================ */
CREATE TABLE dbo.tb_transacoes (
    transacao_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    transacao_uuid UNIQUEIDENTIFIER NOT NULL,
    transacao_valor DECIMAL(18,2) NOT NULL,
    transacao_data DATE NOT NULL,
    transacao_tipo CHAR(1) NOT NULL, -- E = entrada, S = saída
    transacao_descricao NVARCHAR(255) NULL,
    categoria_id INT NOT NULL,
    usuario_id INT NOT NULL,
    CONSTRAINT FK_transacoes_categoria FOREIGN KEY (categoria_id) REFERENCES dbo.tb_categorias (categoria_id),
    CONSTRAINT FK_transacoes_usuario FOREIGN KEY (usuario_id) REFERENCES dbo.tb_usuarios (usuario_id)
);
GO

/* ============================================================
   TABELA: DESPESAS FIXAS
   ============================================================ */
   CREATE TABLE dbo.tb_despesas_fixas (
        despesa_fixa_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        despesa_fixa_uuid UNIQUEIDENTIFIER NOT NULL,
        usuario_id INT NOT NULL,
        categoria_id INT NOT NULL,
        valor DECIMAL(18,2) NOT NULL,
        dia_vencimento INT NOT NULL,    
        data_criacao DATETIME NOT NULL DEFAULT GETDATE(),        
        FOREIGN KEY (usuario_id) REFERENCES dbo.tb_usuarios(usuario_id),         
        FOREIGN KEY (categoria_id) REFERENCES dbo.tb_categorias(categoria_id)    
);
GO


/* ============================================================
   TABELA: ORÇAMENTOS
   ============================================================ */
CREATE TABLE dbo.tb_orcamentos (
    orcamento_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    orcamento_uuid UNIQUEIDENTIFIER NOT NULL,
    orcamento_ano INT NOT NULL,
    orcamento_mes INT NOT NULL,
    orcamento_tipo CHAR(1) NOT NULL, -- E = Receita | S = Despesa
    orcamento_valor DECIMAL(18,2) NOT NULL,
    usuario_id INT NOT NULL,
    categoria_id INT NOT NULL,
    FOREIGN KEY (usuario_id) REFERENCES dbo.tb_usuarios (usuario_id),    
    FOREIGN KEY (categoria_id) REFERENCES dbo.tb_categorias (categoria_id) 
);
GO



/* ============================================
   CONSTRAINTS
   ============================================ */

ALTER TABLE tb_usuarios ADD CONSTRAINT UQ_usuario_email UNIQUE (usuario_email);
ALTER TABLE tb_usuarios ADD CONSTRAINT UQ_usuarios_uuid UNIQUE (usuario_uuid);

ALTER TABLE tb_categorias ADD CONSTRAINT CK_categoria_tipo CHECK (categoria_tipo IN ('E', 'S'));
ALTER TABLE tb_categorias ADD CONSTRAINT UQ_categorias_uuid UNIQUE (categoria_uuid);

ALTER TABLE tb_transacoes ADD CONSTRAINT CK_transacao_tipo CHECK (transacao_tipo IN ('E', 'S'));
ALTER TABLE tb_transacoes ADD CONSTRAINT UQ_transacoes_uuid UNIQUE (transacao_uuid);

ALTER TABLE tb_despesas_fixas ADD CONSTRAINT CK_despfixas_dia CHECK (dia_vencimento BETWEEN 1 AND 31);
ALTER TABLE tb_despesas_fixas ADD CONSTRAINT UQ_despesas_fixas_uuid UNIQUE (despesa_fixa_uuid);

ALTER TABLE tb_orcamentos ADD CONSTRAINT UQ_orcamentos_uuid UNIQUE (orcamento_uuid);
ALTER TABLE tb_orcamentos ADD CONSTRAINT UQ_orcamento_usuario_categoria_mes UNIQUE (usuario_id, categoria_id, orcamento_ano, orcamento_mes);
ALTER TABLE tb_orcamentos ADD CONSTRAINT CK_orcamento_mes CHECK (orcamento_mes BETWEEN 1 AND 12);
ALTER TABLE tb_orcamentos ADD CONSTRAINT CK_orcamento_tipo CHECK (orcamento_tipo IN ('E','S'));


/* ============================================
   INDEX
   ============================================ */

CREATE INDEX IX_usuarios_uuid ON tb_usuarios (usuario_uuid);

CREATE INDEX IX_categorias_usuario ON tb_categorias (usuario_id);
CREATE INDEX IX_categorias_pai ON tb_categorias (categoria_pai_id);

CREATE INDEX IX_transacoes_usuario_data ON tb_transacoes (usuario_id, transacao_data);
CREATE INDEX IX_transacoes_usuario_mes ON tb_transacoes (usuario_id, transacao_data) INCLUDE (transacao_valor, transacao_tipo, categoria_id);
CREATE INDEX IX_transacoes_categoria  ON tb_transacoes (categoria_id);

CREATE INDEX IX_despesas_fixas_usuario ON tb_despesas_fixas (usuario_id);
CREATE INDEX IX_despesas_fixas_categoria ON tb_despesas_fixas (categoria_id);

CREATE INDEX IX_orcamentos_usuario_mes ON tb_orcamentos (usuario_id, orcamento_ano, orcamento_mes);
CREATE INDEX IX_orcamentos_categoria ON tb_orcamentos (categoria_id);
CREATE INDEX IX_orcamentos_usuario_mes_tipo ON tb_orcamentos (usuario_id, orcamento_ano, orcamento_mes, orcamento_tipo);







