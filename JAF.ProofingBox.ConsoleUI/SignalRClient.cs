using JAF.Utility;
namespace JAF.ProofingBox.ConsoleUI
{
    public class SignalRClient : SignalRConnection
    {
        public SignalRClient(string hubAddress) : base(hubAddress)
        {
        }

        public SignalRClient(string hubAddress, string owner) : base(hubAddress, owner)
        {
        }

        public override void OnSend(string user, string message)
        {
            Console.WriteLine($"{user}: {message}");
        }
    }
}
