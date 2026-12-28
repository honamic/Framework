using Honamic.Framework.Utilities.Cryptography;
using Honamic.Framework.Domain;
using IdGen;
using Microsoft.Extensions.DependencyInjection;

namespace Honamic.Framework.Tools.IdGeneration;
public static class ServiceCollectionExtensions
{
    /// <param name="options">
    /// The generator options. When null, IdGen's defaults are used except that a full sequence (4,096 ids in
    /// one millisecond) waits for the next millisecond instead of throwing <see cref="SequenceOverflowException"/>.
    /// The wait can last one tick of the system timer, about 16 ms on Windows.
    /// Options passed here are used as they are, and IdGen's own default strategy is to throw.
    /// </param>
    public static void AddSnowflakeIdGenerator(this IServiceCollection services, IdGeneratorOptions? options = null)
    {
        options ??= new IdGeneratorOptions(sequenceOverflowStrategy: SequenceOverflowStrategy.SpinWait);

        services.AddSingleton(sp =>
        {
            int maxWorkerId = (1 << options.IdStructure.GeneratorIdBits) - 1;
            var workerId = WorkerIdGenerator.GenerateWorkerId(maxWorkerId);

            return new IdGenerator(workerId, options);
        });

        services.AddSingleton<IIdGenerator, SnowflakeIdGenerator>();
    }
}