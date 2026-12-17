using Nove.DataAccess;
using Nove.Helpers;

namespace Nove.AbstractClasses
{
    /// <summary>
    /// ABSTRACTION: one contract for every way of paying. POLYMORPHISM: Checkout calls Validate() on
    /// whichever concrete method the customer picked, without knowing which one it is.
    /// The card / bKash number is validated and then discarded; only the method name and the
    /// Transaction ID are stored (the schema has no column for card numbers, by design).
    /// </summary>
    public abstract class PaymentMethod
    {
        /// <summary>The exact text stored in Orders.PaymentMethod.</summary>
        public abstract string Name { get; }
        public virtual bool NeedsNumber { get { return false; } }
        public virtual string NumberLabel { get { return ""; } }
        public virtual bool NeedsTransactionId { get { return false; } }
        public virtual bool IsOnline { get { return false; } }
        public abstract string Instruction { get; }

        /// <summary>Throws NoveException with a user-friendly message when the details are not acceptable.</summary>
        public void Validate(string number, string transactionId)
        {
            ValidateNumber(number);
            ValidateTransactionId(transactionId);
        }

        /// <summary>Checks the bKash / card number (nothing to check for cash).</summary>
        public virtual void ValidateNumber(string number) { }

        public virtual void ValidateTransactionId(string transactionId)
        {
            if (NeedsTransactionId) CheckTransactionId(transactionId);
        }

        protected static void CheckTransactionId(string txn)
        {
            if (string.IsNullOrWhiteSpace(txn) || txn.Trim().Length < 6 || txn.Trim().Length > 40)
                throw new NoveException("Enter the Transaction ID (6 to 40 characters).");
            foreach (char c in txn.Trim())
                if (!char.IsLetterOrDigit(c)) throw new NoveException("Transaction ID can contain letters and digits only.");
        }

        public override string ToString() { return Name; }

        public static PaymentMethod[] All()
        {
            return new PaymentMethod[] { new CashOnDeliveryPayment(), new BkashPayment(), new CardPayment() };
        }
    }

    public class CashOnDeliveryPayment : PaymentMethod
    {
        public override string Name { get { return "Cash on Delivery"; } }
        public override string Instruction { get { return "Pay in cash when the courier hands over your parcel."; } }
    }

    public class BkashPayment : PaymentMethod
    {
        public override string Name { get { return "bKash"; } }
        public override bool NeedsNumber { get { return true; } }
        public override string NumberLabel { get { return "bKash number"; } }
        public override bool NeedsTransactionId { get { return true; } }
        public override bool IsOnline { get { return true; } }
        public override string Instruction { get { return "Enter your bKash number and the Transaction ID from the bKash confirmation."; } }

        public override void ValidateNumber(string number)
        {
            if (!Validator.IsPhone(number)) throw new NoveException("Enter a valid bKash number (e.g. 01711223344).");
        }
    }

    public class CardPayment : PaymentMethod
    {
        public override string Name { get { return "Card"; } }
        public override bool NeedsNumber { get { return true; } }
        public override string NumberLabel { get { return "Card number"; } }
        public override bool NeedsTransactionId { get { return true; } }
        public override bool IsOnline { get { return true; } }
        public override string Instruction { get { return "Enter your card number (it is checked but never saved) and the Transaction ID."; } }

        public override void ValidateNumber(string number)
        {
            if (!Validator.PassesLuhn(number)) throw new NoveException("The card number is not valid. Check the digits and try again.");
        }
    }
}
