using System.Text;
using Portal.CLI;
using Portal.CLI.Commands;
using Portal.CLI.Infrastructure;

if (args is [SandboxWorkerHost.CommandName])
{
    return await SandboxWorkerHost.RunAsync();
}

Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
return await new CommandLineApplication(new CliServices()).RunAsync(args);
