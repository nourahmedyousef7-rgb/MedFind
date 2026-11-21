USE MedFind
GO
CREATE VIEW AvailableStock AS
SELECT s.pharmacy_id, s.medicine_id, s.quantity, s.price, s.expiry_date, s.min_qty,
       s.quantity - COALESCE((
           SELECT SUM(r.quantity) FROM Reservation r
           WHERE r.pharmacy_id = s.pharmacy_id AND r.medicine_id = s.medicine_id
             AND r.status = 'Active' AND r.deadline > SYSDATETIME()), 0) AS available
FROM PharmacyStock s;
