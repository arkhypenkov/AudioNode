using AudioNode;
using AudioNode.Audio;
using AudioNode.Devices;
using AudioNode.Services;

using Gma.System.MouseKeyHook;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

Directory.SetCurrentDirectory(AppContext.BaseDirectory);

var configuration = new ConfigurationBuilder().AddIniFile("settings.ini").Build();
var options = configuration.GetSection("Application").Get<AppOptions>();
if (options == null)
{
    throw new Exception("Failed to load configuration file. Make sure 'settings.ini' exists and is properly formatted.");
}

var services = new ServiceCollection();

services.AddSingleton<AppOptions>(options);
services.AddSingleton<IKeyboardMouseEvents>(Hook.GlobalEvents());

services.AddSingleton<IDeviceProvider, DefaultDeviceProvider>();

services.AddSingleton<IOutputAudioHandler, OutputAudioHandler>();
services.AddSingleton<ILoopbackHandler, StartLoopbackHandler>();
services.AddSingleton<INoiseTestHandler, NoiseTestHandler>();
services.AddSingleton<IMuteHandler, MuteHandler>();

services.AddSingleton<IAudioDispatcher, AudioDispatcher>();

services.AddSingleton<ISettingsService, SettingsService>();
services.AddSingleton<IHotkeyObserver, HotkeyObserver>();

services.AddSingleton<AppHost>();

using var provider = services.BuildServiceProvider();

var app = provider.GetRequiredService<AppHost>();
app.Run();
