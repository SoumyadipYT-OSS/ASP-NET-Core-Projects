USE CalculatorDB;
GO

SELECT
    @@SPID AS CurrentSessionID,
    @@TRANCOUNT AS OpenTransactionCount;
GO


USE CalculatorDB;
GO

SELECT
    r.session_id,
    r.status,
    r.command,
    r.blocking_session_id,
    r.wait_type,
    r.wait_time,
    r.total_elapsed_time,
    DB_NAME(r.database_id) AS DatabaseName
FROM sys.dm_exec_requests AS r
WHERE r.database_id = DB_ID('CalculatorDB')
  AND r.session_id <> @@SPID;


SELECT
    s.session_id,
    s.login_name,
    s.host_name,
    s.program_name,
    s.status,
    s.open_transaction_count,
    r.command,
    r.status AS request_status,
    r.wait_type,
    t.text AS SQLText
FROM sys.dm_exec_sessions AS s
LEFT JOIN sys.dm_exec_requests AS r
    ON s.session_id = r.session_id
OUTER APPLY sys.dm_exec_sql_text(
    r.sql_handle
) AS t
WHERE s.session_id = 72;





DBCC OPENTRAN('CalculatorDB');


SELECT
    @@SPID AS SessionID,
    @@TRANCOUNT AS OpenTransactionCount;

KILL 72;