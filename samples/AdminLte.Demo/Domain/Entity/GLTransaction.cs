namespace AdminLte.Demo.Domain.Entity
{
    public class GLTransaction
    {
        public string AccountNo { get; set; } = "";

        public string PostingDate { get; set; }

        public string ValueDate { get; set; }

        public string BatchId { get; set; } = "";

        public string PostingBranch { get; set; } = "";

        public string UniqueReferenceNo { get; set; } = "";

        public string DebitCredit { get; set; } = "";

        public decimal Amount { get; set; }

        public string TransactionCode { get; set; } = "";

        public string TransactionName { get; set; } = "";

        public string Currency { get; set; } = "";

        public string TimeStamp { get; set; } = "";

        public string UniqueId { get; set; } = "";

        public string Narrative1 { get; set; } = "";

        public string Narrative2 { get; set; } = "";

        public string RRN { get; set; } = "";

        public string AuthCode { get; set; } = "";

        public string Narrative3 { get; set; } = "";

        public string Narrative4 { get; set; } = "";

        public string UploadedFile { get; set; } = "";
    }
}
