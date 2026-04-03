CREATE TABLE t_activation(
    id VARCHAR(256) NOT NULL PRIMARY KEY,
    serialNumberId VARCHAR(256) NOT NULL,
    hardwareId VARCHAR(256) NOT NULL,
    enabled BIT NOT NULL
);