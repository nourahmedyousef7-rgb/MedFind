-- 02_views
USE MedFind
GO

-- One row per batch. available = batch quantity minus the Active,
-- not-yet-expired reservations on that batch.
-- First half: batches that have such reservations. Second half: batches that have none.
CREATE VIEW AvailableStock (pharmacy_id, medicine_id, batch_no, quantity, price, expiry_date, available)
AS SELECT S.pharmacy_id, S.medicine_id, S.batch_no, S.quantity, S.price, S.expiry_date,
          S.quantity - SUM(R.quantity)
   FROM   BatchStock S, Reservation R
   WHERE  S.pharmacy_id = R.pharmacy_id
     AND  S.medicine_id = R.medicine_id
     AND  S.batch_no = R.batch_no
     AND  R.status = 'Active' AND R.deadline > GETDATE()
   GROUP BY S.pharmacy_id, S.medicine_id, S.batch_no, S.quantity, S.price, S.expiry_date
   UNION
   SELECT S.pharmacy_id, S.medicine_id, S.batch_no, S.quantity, S.price, S.expiry_date,
          S.quantity
   FROM   BatchStock S
   WHERE  NOT EXISTS (SELECT *
                      FROM   Reservation R
                      WHERE  R.pharmacy_id = S.pharmacy_id
                        AND  R.medicine_id = S.medicine_id
                        AND  R.batch_no = S.batch_no
                        AND  R.status = 'Active' AND R.deadline > GETDATE());
GO

-- One row per pharmacy and medicine, counting only batches that still have
-- boxes available and have not expired. A pharmacy with nothing available has no row.
CREATE VIEW PharmacyAvailability (pharmacy_id, medicine_id, available, max_batch_available,
                                  min_price, max_price)
AS SELECT pharmacy_id, medicine_id, SUM(available), MAX(available), MIN(price), MAX(price)
   FROM   AvailableStock
   WHERE  available > 0 AND expiry_date > GETDATE()
   GROUP BY pharmacy_id, medicine_id;
GO

--Rating view
CREATE VIEW PharmacyRating (pharmacy_id, avg_rating)
AS SELECT R.pharmacy_id, ROUND(AVG(T.stars * 1.0), 1)
   FROM   Rating T, Reservation R
   WHERE  T.reservation_id = R.reservation_id
   GROUP BY R.pharmacy_id
   UNION
   SELECT P.pharmacy_id, NULL
   FROM   Pharmacy P
   WHERE  NOT EXISTS (SELECT *
                      FROM   Rating T, Reservation R
                      WHERE  T.reservation_id = R.reservation_id
                        AND  R.pharmacy_id = P.pharmacy_id);
GO
