DROP TABLE IF EXISTS child;

CREATE TABLE child (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	name TEXT NOT NULL,
	birth_date DATE NOT NULL,
	country TEXT NOT NULL,
	created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);
