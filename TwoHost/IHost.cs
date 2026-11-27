namespace TwoHost
{
    public class Hosts : IHostedService
    {
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await Task.Delay(2000);
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.Delay(2000);
        }
    }
}
