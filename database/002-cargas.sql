USE financas;
GO

/* ==================================================================================
1. CONFIGURAÇÃO DE PARÂMETROS
================================================================================== 
*/
DECLARE @AnoAlvo INT = 2026; -- <--- MUDE O ANO AQUI (2023, 2024, 2025, etc)
DECLARE @EmailDemo VARCHAR(100) = 'demofinancas@gmail.com';

PRINT 'Iniciando carga completa para o usuário: ' + @EmailDemo + ' no ano ' + CAST(@AnoAlvo AS VARCHAR);

INSERT INTO [dbo].[tb_usuarios] ([usuario_uuid],[usuario_nome],[usuario_email],[usuario_senha],[usuario_saldo_cadastro],[usuario_ativo]) VALUES (NEWID(),'demofinancas', @EmailDemo,'m1eq2qV7+amvRd+HsOCUMg==',0,1); --Senha = paradise

DECLARE @usuario_id INT
DECLARE @categoria_pai_id INT 
DECLARE @categoria_pai_id_alimentacao INT 
DECLARE @categoria_pai_id_animais INT 
DECLARE @categoria_pai_id_automovel INT 
DECLARE @categoria_pai_id_banco INT 
DECLARE @categoria_pai_id_bemestar INT 
DECLARE @categoria_pai_id_cuidadospessoais INT
DECLARE @categoria_pai_id_diversao INT
DECLARE @categoria_pai_id_dividas INT
DECLARE @categoria_pai_id_educacao INT
DECLARE @categoria_pai_id_filantropia INT
DECLARE @categoria_pai_id_saude INT 
DECLARE @categoria_pai_id_moradia INT 


--Usuario
SELECT @usuario_id = usuario_id FROM [dbo].[tb_usuarios] WHERE [usuario_email] = @EmailDemo;

-- RECEITAS
INSERT INTO tb_categorias ([categoria_uuid],[categoria_nome],[categoria_tipo],[categoria_icone],[categoria_pai_id],[usuario_id]) VALUES

(NEWID(), 'SALÁRIO',        'E', 'wallet',          NULL, @usuario_id),
(NEWID(), 'ALUGUEL',        'E', 'home',            NULL, @usuario_id),
(NEWID(), 'FREELANCE',      'E', 'briefcase',       NULL, @usuario_id),
(NEWID(), 'COMISSÃO',       'E', 'percent',         NULL, @usuario_id),
(NEWID(), 'BONUS',          'E', 'award',           NULL, @usuario_id),
(NEWID(), 'INVESTIMENTOS',  'E', 'trending-up',     NULL, @usuario_id),
(NEWID(), 'DIVIDENDOS',     'E', 'bar-chart-3',     NULL, @usuario_id),
(NEWID(), 'JUROS',          'E', 'line-chart',      NULL, @usuario_id),
(NEWID(), 'REEMBOLSO',      'E', 'rotate-ccw',      NULL, @usuario_id),
(NEWID(), 'PRESENTES',      'E', 'gift',            NULL, @usuario_id),
(NEWID(), 'PREMIAÇÃO',      'E', 'trophy',          NULL, @usuario_id),
(NEWID(), 'VENDA DE BENS',  'E', 'shopping-bag',    NULL, @usuario_id),
(NEWID(), 'OUTROS',         'E', 'more-horizontal', NULL, @usuario_id);


-- DESPESAS
-- *** Categorias Principais ***
INSERT INTO tb_categorias ([categoria_uuid],[categoria_nome], [categoria_tipo], [categoria_icone], [categoria_pai_id], [usuario_id]) VALUES
(NEWID(), 'ALIMENTAÇÃO', 		'S', 'utensils', 		NULL, @usuario_id),
(NEWID(), 'ANIMAIS', 			'S', 'paw-print', 		NULL, @usuario_id),
(NEWID(), 'AUTOMÓVEL',   		'S', 'car',            	NULL, @usuario_id),
(NEWID(), 'BANCO',       		'S','landmark',       	NULL, @usuario_id),
(NEWID(), 'BEM-ESTAR',   		'S','heart',          	NULL, @usuario_id),
(NEWID(), 'CUIDADOS PESSOAIS', 	'S','scissors', 		NULL, @usuario_id),
(NEWID(), 'DIVERSÃO',    		'S','gamepad-2',      	NULL, @usuario_id),
(NEWID(), 'DIVIDAS',     		'S','alert-triangle', 	NULL, @usuario_id),
(NEWID(), 'EDUCAÇÃO',    		'S','graduation-cap', 	NULL, @usuario_id),
(NEWID(), 'MORADIA',     		'S','home',           	NULL, @usuario_id),
(NEWID(), 'FILANTROPIA', 		'S','hand-heart',     	NULL, @usuario_id),
(NEWID(), 'SAÚDE',       		'S','heart-pulse',    	NULL, @usuario_id);

-- *** Subcategorias ***
SELECT @categoria_pai_id_alimentacao =		categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'ALIMENTAÇÃO';
SELECT @categoria_pai_id_animais =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'ANIMAIS';
SELECT @categoria_pai_id_automovel =		categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'AUTOMÓVEL';
SELECT @categoria_pai_id_banco =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'BANCO';
SELECT @categoria_pai_id_bemestar =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'BEM-ESTAR';
SELECT @categoria_pai_id_cuidadospessoais = categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'CUIDADOS PESSOAIS';
SELECT @categoria_pai_id_diversao =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'DIVERSÃO';
SELECT @categoria_pai_id_dividas =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'DIVIDAS';
SELECT @categoria_pai_id_educacao =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'EDUCAÇÃO'
SELECT @categoria_pai_id_filantropia =		categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'FILANTROPIA';
SELECT @categoria_pai_id_saude =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'SAÚDE';
SELECT @categoria_pai_id_moradia =			categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND  categoria_nome = 'MORADIA';

INSERT INTO tb_categorias ([categoria_uuid],[categoria_nome], [categoria_tipo], [categoria_icone], [categoria_pai_id], [usuario_id]) VALUES

(NEWID(),'MERCADO',			'S', 'shopping-cart',			@categoria_pai_id_alimentacao, @usuario_id), -- ALIMENTACAO
(NEWID(),'RESTAURANTE',		'S', 'utensils',				@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'LANCHONETE',		'S', 'sandwich',				@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'IFOOD',			'S', 'bike',					@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'PADARIA',			'S', 'croissant',				@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'PIZZARIA',		'S', 'pizza',					@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'DOCERIA',			'S', 'cake',					@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'SORVETERIA',		'S', 'ice-cream',				@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'SACOLÃO',			'S', 'shopping-basket',			@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'FRUTARIA',		'S', 'apple',					@categoria_pai_id_alimentacao, @usuario_id),
(NEWID(),'OUTROS',			'S', 'more-horizontal',			@categoria_pai_id_alimentacao, @usuario_id),

(NEWID(),'BANHO E TOSA',	'S','scissors',					@categoria_pai_id_animais,@usuario_id), --ANIMAIS
(NEWID(),'REMÉDIO',			'S','pill',						@categoria_pai_id_animais,@usuario_id),
(NEWID(),'RAÇÃO',			'S','bone',						@categoria_pai_id_animais,@usuario_id),
(NEWID(),'VACINA',			'S','syringe',					@categoria_pai_id_animais,@usuario_id),
(NEWID(),'VETERINARIO',		'S','stethoscope',				@categoria_pai_id_animais,@usuario_id),
(NEWID(),'PETISCO',			'S','cookie',					@categoria_pai_id_animais,@usuario_id),
(NEWID(),'OUTROS',			'S','more-horizontal',			@categoria_pai_id_animais,@usuario_id),

(NEWID(),'ACESSÓRIOS',		'S','settings',					@categoria_pai_id_automovel,@usuario_id), --AUTOMOVEL
(NEWID(),'COMBUSTIVEL',		'S','fuel',						@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'FINANCIAMENTO',	'S','credit-card',				@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'IPVA',			'S','file-text',				@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'LICENCIAMENTO',	'S','clipboard-check',			@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'MANUTENÇÃO',		'S','wrench',					@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'MULTA',			'S','alert-triangle',			@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'PEDAGIO',			'S','road',						@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'SEGURO',			'S','shield-check',				@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'UBER',			'S','car',						@categoria_pai_id_automovel,@usuario_id),
(NEWID(),'OUTROS',			'S','more-horizontal',			@categoria_pai_id_automovel,@usuario_id),

(NEWID(),'TARIFAS',			'S','receipt',					@categoria_pai_id_banco,@usuario_id), --BANCO
(NEWID(),'PACOTE',			'S','layers',					@categoria_pai_id_banco,@usuario_id),
(NEWID(),'JUROS',			'S','percent',					@categoria_pai_id_banco,@usuario_id),
(NEWID(),'OUTROS',			'S','more-horizontal',			@categoria_pai_id_banco,@usuario_id),

(NEWID(),'ACADEMIA',			'S','dumbbell',				@categoria_pai_id_bemestar,@usuario_id), -- BEM-ESTAR
(NEWID(),'MASSAGEM',			'S','hand-heart',			@categoria_pai_id_bemestar,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_bemestar,@usuario_id),

(NEWID(),'CABELO',				'S','scissors',				@categoria_pai_id_cuidadospessoais,@usuario_id), -- CUIDADOS PESSOAIS
(NEWID(),'ROUPA',				'S','shirt',				@categoria_pai_id_cuidadospessoais,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_cuidadospessoais,@usuario_id),

(NEWID(),'CINEMA',				'S','film',					@categoria_pai_id_diversao,@usuario_id), --DIVERSAO
(NEWID(),'COMPUTADOR',			'S','monitor',				@categoria_pai_id_diversao,@usuario_id),
(NEWID(),'MUSICA',				'S','music',				@categoria_pai_id_diversao,@usuario_id),
(NEWID(),'LIVRO',				'S','book-open',			@categoria_pai_id_diversao,@usuario_id),
(NEWID(),'VIAGEM',				'S','plane',				@categoria_pai_id_diversao,@usuario_id),
(NEWID(),'CELULAR',				'S','smartphone',			@categoria_pai_id_diversao,@usuario_id),
(NEWID(),'FESTA',				'S','party-popper',			@categoria_pai_id_diversao,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_diversao,@usuario_id),

(NEWID(),'CARTAO DE CREDITO',	'S','credit-card',			@categoria_pai_id_dividas,@usuario_id), -- DIVIDAS
(NEWID(),'EMPRESTIMO',			'S','hand-coins',			@categoria_pai_id_dividas,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_dividas,@usuario_id),

(NEWID(),'CURSO',				'S','book-open',			@categoria_pai_id_educacao,@usuario_id), -- EDUCAÇAO
(NEWID(),'FACULDADE',			'S','graduation-cap',		@categoria_pai_id_educacao,@usuario_id),
(NEWID(),'IDIOMA',				'S','languages',			@categoria_pai_id_educacao,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_educacao,@usuario_id),

(NEWID(),'CARIDADE',			'S','hand-heart',			@categoria_pai_id_filantropia,@usuario_id), -- FILANTROPIA
(NEWID(),'PRESENTES',			'S','gift',					@categoria_pai_id_filantropia,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_filantropia,@usuario_id),

(NEWID(),'ALUGUEL',				'S','home',				@categoria_pai_id_moradia,@usuario_id), --MORADIA
(NEWID(),'AGUA',				'S','droplets',				@categoria_pai_id_moradia,@usuario_id), 
(NEWID(),'LUZ',					'S','zap',					@categoria_pai_id_moradia,@usuario_id),
(NEWID(),'GAS',					'S','flame',				@categoria_pai_id_moradia,@usuario_id),
(NEWID(),'INTERNET',			'S','wifi',					@categoria_pai_id_moradia,@usuario_id),
(NEWID(),'IPTU',				'S','file-text',			@categoria_pai_id_moradia,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_moradia,@usuario_id),

(NEWID(),'CONVENIO',			'S','shield-plus',			@categoria_pai_id_saude,@usuario_id), -- SAUDE
(NEWID(),'MÉDICO',				'S','stethoscope',			@categoria_pai_id_saude,@usuario_id),
(NEWID(),'REMEDIO',				'S','pill',					@categoria_pai_id_saude,@usuario_id),
(NEWID(),'DENTISTA',			'S','tooth',				@categoria_pai_id_saude,@usuario_id),
(NEWID(),'PSICOLOGO',			'S','brain',				@categoria_pai_id_saude,@usuario_id),
(NEWID(),'OUTROS',				'S','more-horizontal',		@categoria_pai_id_saude,@usuario_id);



/* ==================================================================================
5. MAPEAMENTO DE IDS PARA TRANSAÇÕES
================================================================================== 
*/

DECLARE @id_salario INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'SALÁRIO');
DECLARE @id_moradia_aluguel INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'ALUGUEL' AND categoria_tipo = 'S');
DECLARE @id_moradia_agua INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'AGUA');
DECLARE @id_moradia_luz INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'LUZ');
DECLARE @id_moradia_internet INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'INTERNET');
DECLARE @id_moradia_gas INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'GAS');
DECLARE @id_moradia_iptu INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'IPTU');
DECLARE @id_alimentacao_mercado INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'MERCADO');
DECLARE @id_alimentacao_restaurante INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'RESTAURANTE');
DECLARE @id_alimentacao_pizzaria INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'PIZZARIA');
DECLARE @id_alimentacao_ifood INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'IFOOD');
DECLARE @id_automovel_combustivel INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'COMBUSTIVEL');
DECLARE @id_animal_banho_tosa INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'BANHO E TOSA');
DECLARE @id_animal_racao INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'RAÇÃO');
DECLARE @id_animal_petisco INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'PETISCO');
DECLARE @id_bemestar_academia INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'ACADEMIA');
DECLARE @id_bemestar_massagem INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'MASSAGEM');
DECLARE @id_cuidados_cabelo INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'CABELO');
DECLARE @id_educacao_idioma INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'IDIOMA');
DECLARE @id_saude_convenio INT = (SELECT categoria_id FROM tb_categorias WHERE usuario_id = @usuario_id AND categoria_nome = 'CONVENIO');


/* ==================================================================================
6. DESPESAS FIXAS (Cadastro base para o dashboard)
================================================================================== 
*/
INSERT INTO tb_despesas_fixas (despesa_fixa_uuid, usuario_id, categoria_id, valor, dia_vencimento) VALUES

(NEWID(), @usuario_id, @id_moradia_aluguel, 1900.00, 10),
(NEWID(), @usuario_id, @id_moradia_agua, 300.00, 10),
(NEWID(), @usuario_id, @id_moradia_luz, 180.00, 15),
(NEWID(), @usuario_id, @id_moradia_internet, 95.00, 10),
(NEWID(), @usuario_id, @id_moradia_iptu, 345.00, 20),
(NEWID(), @usuario_id, @id_moradia_gas, 110.00, 15),
(NEWID(), @usuario_id, @id_animal_banho_tosa, 150.00, 15),
(NEWID(), @usuario_id, @id_saude_convenio, 405.00, 25);


/* ==================================================================================
7. LOOP MENSAL - GERAÇÃO DE DADOS DINÂMICOS
================================================================================== 
*/
DECLARE @mes INT = 1;
WHILE @mes <= 12
BEGIN
    -- ORÇAMENTO MENSAL (PLANEJADO)
    INSERT INTO tb_orcamentos (orcamento_uuid, orcamento_ano, orcamento_mes, orcamento_tipo, orcamento_valor, usuario_id, categoria_id) VALUES
    (NEWID(), @AnoAlvo, @mes, 'E', 12600.00, @usuario_id, @id_salario),
	(NEWID(), @AnoAlvo, @mes, 'S', 350.00, @usuario_id, @id_moradia_agua),
	(NEWID(), @AnoAlvo, @mes, 'S', 200.00, @usuario_id, @id_moradia_luz),
	(NEWID(), @AnoAlvo, @mes, 'S', 95.00, @usuario_id, @id_moradia_internet),
	(NEWID(), @AnoAlvo, @mes, 'S', 345.00, @usuario_id, @id_moradia_iptu),
	(NEWID(), @AnoAlvo, @mes, 'S', 110.00, @usuario_id, @id_moradia_gas),
	(NEWID(), @AnoAlvo, @mes, 'S', 1900.00, @usuario_id, @id_moradia_aluguel),	   
    (NEWID(), @AnoAlvo, @mes, 'S', 405.00, @usuario_id, @id_saude_convenio),
	(NEWID(), @AnoAlvo, @mes, 'S', 200.00, @usuario_id, @id_automovel_combustivel),
	(NEWID(), @AnoAlvo, @mes, 'S', 500.00, @usuario_id, @id_alimentacao_mercado),
	(NEWID(), @AnoAlvo, @mes, 'S', 250.00, @usuario_id, @id_alimentacao_restaurante),
	(NEWID(), @AnoAlvo, @mes, 'S', 400.00, @usuario_id, @id_alimentacao_ifood),
	(NEWID(), @AnoAlvo, @mes, 'S', 150.00, @usuario_id, @id_animal_banho_tosa);


    -- TRANSAÇÕES: RECEITA (Salário)
    INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
    VALUES (NEWID(), 12600.00, DATEFROMPARTS(@AnoAlvo, @mes, 5), 'E', 'Salário Mensal', @id_salario, @usuario_id);

    -- TRANSAÇÕES: DESPESAS
	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 1900.00, DATEFROMPARTS(@AnoAlvo, @mes, 7), 'S', '', @id_moradia_aluguel, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 450.00, DATEFROMPARTS(@AnoAlvo, @mes, 8), 'S', '', @id_moradia_agua, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 350.00, DATEFROMPARTS(@AnoAlvo, @mes, 9), 'S', '', @id_moradia_luz, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 450.00, DATEFROMPARTS(@AnoAlvo, @mes, 11), 'S', '', @id_alimentacao_mercado, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 110.00, DATEFROMPARTS(@AnoAlvo, @mes, 12), 'S', '', @id_moradia_gas, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 345.00, DATEFROMPARTS(@AnoAlvo, @mes, 15), 'S', '', @id_moradia_iptu, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 300.00, DATEFROMPARTS(@AnoAlvo, @mes, 16), 'S', '', @id_alimentacao_restaurante, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 65.00, DATEFROMPARTS(@AnoAlvo, @mes, 17), 'S', '', @id_alimentacao_pizzaria, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 55.00, DATEFROMPARTS(@AnoAlvo, @mes, 19), 'S', '', @id_alimentacao_ifood, @usuario_id);
	
	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 110.00, DATEFROMPARTS(@AnoAlvo, @mes, 20), 'S', '', @id_automovel_combustivel, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 150.00, DATEFROMPARTS(@AnoAlvo, @mes, 21), 'S', '', @id_animal_banho_tosa, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 25.00, DATEFROMPARTS(@AnoAlvo, @mes, 22), 'S', '', @id_animal_petisco, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 222.00, DATEFROMPARTS(@AnoAlvo, @mes, 23), 'S', '', @id_bemestar_academia, @usuario_id);
	
	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 110.00, DATEFROMPARTS(@AnoAlvo, @mes, 24), 'S', '', @id_bemestar_massagem, @usuario_id);
	
	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 95.00, DATEFROMPARTS(@AnoAlvo, @mes, 25), 'S', '', @id_cuidados_cabelo, @usuario_id);
	
	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 150.00, DATEFROMPARTS(@AnoAlvo, @mes, 26), 'S', '', @id_educacao_idioma, @usuario_id);

	INSERT INTO tb_transacoes (transacao_uuid, transacao_valor, transacao_data, transacao_tipo, transacao_descricao, categoria_id, usuario_id)
	VALUES (NEWID(), 333.00, DATEFROMPARTS(@AnoAlvo, @mes, 28), 'S', '', @id_saude_convenio, @usuario_id);


    SET @mes = @mes + 1;
END

PRINT 'Carga finalizada com sucesso!';
GO
