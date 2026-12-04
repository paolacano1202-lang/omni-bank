//Aprendí que no basta con saber cuánto hay ahora: también importa poder ver cómo se llegó hasta ahí, paso a paso. Guardar el antes y el después de cada movimiento deja una huella clara, y con esa huella se puede revisar cualquier cuenta y detectar si algo no cuadra.

using System.Security.Cryptography;

INSERT INTO audit.universal_cdc_ledger(source_table, event_type, record_id, payload)
   VALUES('core.accounts','BALANCE_UPDATED', NEW.account_id,
       jsonb_build_object('old_balance', OLD.balance, 'new_balance', NEW.balance));
END IF;
RETURN NEW;
END; $$;
CREATE TRIGGER trg_log_account_balance AFTER UPDATE OF balance ON core.accounts
FOR EACH ROW EXECUTE FUNCTION audit.fn_log_account_balance();
SELECT a.account_number, a.balance AS before_balance,
       (SELECT COUNT(*) FROM audit.universal_cdc_ledger l
        WHERE l.record_id = a.account_id AND l.event_type = 'BALANCE_UPDATED') AS before_events
FROM core.accounts a WHERE a.account_number='ACCT-3001';
--Ajuste reproducible que deja un evento para la búsqueda del día 26.
UPDATE core.accounts SET balance=balance+1, updated_at = CURRENT_TIMESTAMP
WHERE account_number='ACCT-3001' AND balance=0;
SELECT event_id, event_type, record_id, payload, recorded_at
FROM audit.universal_cdc_ledger
WHERE event_type='BALANCE_UPDATED' ORDER BY event_id;
--Una asignación sin cambio no debe generar otro evento.
UPDATE core.accounts SET balance=balance WHERE account_number='ACCT-3001';
SELECT COUNT(*) AS balance_events_after_noop
FROM audit.universal_cdc_ledger WHERE event_type='BALANCE_UPDATED';