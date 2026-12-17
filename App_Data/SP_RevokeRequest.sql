-- =============================================
-- Author:      TSD
-- Description: Revoke a request ticket and log the activity
-- Parameters:
--   @TicketId  - The ticket to revoke
--   @RevokedBy - DomainId of the user revoking the request
--   @Remark    - Reason for revocation
-- =============================================

IF OBJECT_ID('dbo.SP_RevokeRequest', 'P') IS NOT NULL
    DROP PROCEDURE dbo.SP_RevokeRequest;
GO

CREATE PROCEDURE [dbo].[SP_RevokeRequest]
(
    @TicketId   BIGINT,
    @RevokedBy  VARCHAR(100),
    @Remark     VARCHAR(500)
)
AS
BEGIN
    SET NOCOUNT ON;

    -- Validate ticket exists and is not already revoked/closed
    IF NOT EXISTS (
        SELECT 1 FROM TSD_RequestTicket
        WHERE  TicketId = @TicketId
          AND  Status NOT IN (3, 14)   -- 3=Closed, 14=Revoked
    )
    BEGIN
        SELECT 0 AS Result;
        RETURN;
    END

    -- Update ticket status to Revoked (14)
    UPDATE TSD_RequestTicket
    SET    Status       = 14,           -- Revoked
           ModifiedDate = GETDATE(),
           ModifiedBy   = @RevokedBy
    WHERE  TicketId = @TicketId;

    -- Log the activity
    INSERT INTO TSD_ActivityLog
    (
        TicketId,
        LogDescription,
        LogDate,
        ActionBy
    )
    VALUES
    (
        @TicketId,
        'Request revoked by ' + @RevokedBy + '. Reason: ' + @Remark,
        GETDATE(),
        @RevokedBy
    );

    -- Return affected rows as success indicator
    SELECT @@ROWCOUNT AS Result;
END
GO
