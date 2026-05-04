-- SalesApi PostgreSQL initialization
CREATE TABLE IF NOT EXISTS venda (
    id               UUID PRIMARY KEY,
    id_comprador     UUID NOT NULL,
    id_veiculo       UUID NOT NULL,
    id_proprietario  UUID NOT NULL,
    data             TIMESTAMP NOT NULL,
    proposta         NUMERIC(18,2) NOT NULL,
    status           VARCHAR(50) NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_venda_veiculo ON venda (id_veiculo);
CREATE INDEX IF NOT EXISTS ix_venda_comprador ON venda (id_comprador);
