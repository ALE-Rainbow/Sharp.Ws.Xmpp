using System;

namespace Sharp.Xmpp.Extensions
{
    /// <summary>
    /// Provides data for the MessageDeliveryReceived event.
    /// </summary>
    public class MessageDeliveryReceivedEventArgs : EventArgs
    {
        /// <summary>
        /// The JID of the user or resource who sent the receipt.
        /// </summary>
        public Jid From
        {
            get;
            private set;
        }

        /// <summary>
        /// The JID of the user or resource who recevied the receipt.
        /// </summary>
        public Jid To
        {
            get;
            private set;
        }

        /// <summary>
        /// The Id of the message which has been delivered
        /// </summary>
        public string MessageId
        {
            get;
            private set;
        }

        /// <summary>
        /// The Id of the message which has been delivered
        /// </summary>
        public ReceiptType ReceiptType
        {
            get;
            private set;
        }

        /// <summary>
        /// The timestamp of the delivery
        /// </summary>
        public DateTime Timestamp
        {
            get;
            private set;
        }

        /// <summary>
        /// Initializes a new instance of the MessageDeliveryReceivedEventArgs class.
        /// </summary>
        public MessageDeliveryReceivedEventArgs(Jid from, Jid to, string messageId, ReceiptType receiptType, DateTime timestamp)
        {
            From = from;
            To = to;
            MessageId = messageId;
            ReceiptType = receiptType;
            Timestamp = timestamp;
        }
    }
}
