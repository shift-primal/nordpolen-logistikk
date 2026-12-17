DROP TABLE IF EXISTS event;
DROP TABLE IF EXISTS wish;
DROP TABLE IF EXISTS child;

CREATE TABLE child (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    name TEXT NOT NULL,
    birth_date DATE NOT NULL,
    country TEXT NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE event (
    id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    child_id UUID NOT NULL REFERENCES child(id) ON DELETE CASCADE,
    description TEXT NOT NULL,
    date DATE NOT NULL,
    points INT NOT NULL CHECK (points BETWEEN -10 AND 10),
    created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE wish (
	id UUID PRIMARY KEY DEFAULT gen_random_uuid(),
	child_id UUID NOT NULL REFERENCES child(id) ON DELETE CASCADE,
	title TEXT NOT NULL,
	description TEXT,
	priority INT NOT NULL CHECK (priority BETWEEN 1 AND 3),
	status TEXT NOT NULL DEFAULT 'pending'
		CHECK (status IN ('pending', 'approved', 'rejected')),
	created_at TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX event_child_id_idx ON event (child_id);
CREATE INDEX wish_child_id_idx ON wish (child_id);
