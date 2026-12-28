namespace Wrapper
{
    using System;
    using System.Runtime.Versioning;
    using System.Threading;
    using System.Threading.Tasks;

    using Core;

    [SupportedOSPlatform("windows")]
    public sealed class KompasBuilder : IPulleyBuilder
    {
        public Task BuildAsync(PulleyParameters parameters)
        {
            ArgumentNullException.ThrowIfNull(parameters);
            if (!OperatingSystem.IsWindows())
            {
                //TODO: RSDN
                throw new PlatformNotSupportedException("Для построения нужна Windows с КОМПАС-3D v25.");
            }

            var completion = new TaskCompletionSource<bool>(
                TaskCreationOptions.RunContinuationsAsynchronously);
            var thread = new Thread(() =>
            {
                try
                {
                    new Builder(parameters, new KompasWrapper()).BuildPulley();
                    completion.SetResult(true);
                }
                catch (Exception exception)
                {
                    completion.SetException(exception);
                }
            });
            thread.Name = "Построение в КОМПАС-3D";
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            return completion.Task;
        }
    }
}
