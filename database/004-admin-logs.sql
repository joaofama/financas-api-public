CREATE TABLE tb_log_admins (
    admin_id INT IDENTITY PRIMARY KEY,
    username NVARCHAR(50) NOT NULL UNIQUE,
    password_hash NVARCHAR(200) NOT NULL,
    active BIT NOT NULL DEFAULT 1
);


INSERT INTO tb_log_admins
(
    username,
    password_hash,
    active
)
VALUES
(
    'admin', --admin
    '$2a$11$DKAM4wrF/qCmUjZQHkt7quoB/.QL8ZEgYyymaSxXaxLHHzQsrF5CO', --admin123
    1
);

