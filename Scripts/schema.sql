CREATE TABLE IF NOT EXISTS customers(
    id INTEGER PRIMARY KEY, 
    name TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS recipients(
    id INTEGER PRIMARY KEY, 
    name TEXT NOT NULL
);
CREATE TABLE IF NOT EXISTS transfers(
    id TEXT PRIMARY KEY DEFAULT (CONCAT(RANDOM(), '-', DATE('now'))), 
    customer_id INTEGER REFERENCES customers(id), 
    recipient_id INTEGER REFERENCES recipients(id), 
    amount REAL CHECK(amount >= 10 AND amount <= 1000),
    fee REAL CHECK(fee = amount * 0.03 OR fee = 2),
    total REAL,
    status TEXT CHECK (status IN ('PENDING', 'PAID', 'FAILED', 'CANCELLED')),
    created_at TEXT GENERATED ALWAYS AS (datetime('now'))
);

INSERT INTO customers
                VALUES (1, 'Nyasha'),
                       (2, 'Rutendo'),
                       (3, 'Anesu');

INSERT INTO recipients
                VALUES (1, 'Jane'),
                       (2, 'John'),
                       (3, 'Jim'),
                       (4, 'Sean');

 