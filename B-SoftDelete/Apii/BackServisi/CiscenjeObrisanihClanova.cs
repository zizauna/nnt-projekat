using Domen;
using Infrastruktura;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Api.BackServisi
{
    public class CiscenjeObrisanihClanova:BackgroundService
    {
       
            private readonly IServiceScopeFactory scopeFactory;
            private readonly SoftDeleteOptions opcije;
            private readonly ILogger<CiscenjeObrisanihClanova> logger;

            public CiscenjeObrisanihClanova(
                IServiceScopeFactory scopeFactory,
                IOptions<SoftDeleteOptions> opcije,
                ILogger<CiscenjeObrisanihClanova> logger)
            {
                this.scopeFactory = scopeFactory;
                this.opcije = opcije.Value;
                this.logger = logger;
            }

            protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                if (!opcije.Ukljucen)
                {
                    logger.LogInformation("Soft delete je isključen (verzija A) – pozadinsko čišćenje ne radi.");
                    return;
                }

                logger.LogInformation(
                    "Pozadinsko čišćenje: proverava na svakih {Provera}, briše članove obrisane pre više od {Rok}.",
                    opcije.ProveraSvakih, opcije.TrajnoObrisiPosle);

                using var timer = new PeriodicTimer(opcije.ProveraSvakih);
                while (await timer.WaitForNextTickAsync(stoppingToken))
                {
                    try
                    {
                        // BackgroundService živi celo vreme (singleton), a DbContext je scoped – zato nov scope
                        using var scope = scopeFactory.CreateScope();
                        var context = scope.ServiceProvider.GetRequiredService<FitnesContext>();

                        var granica = DateTime.UtcNow - opcije.TrajnoObrisiPosle;
                        var obrisano = await context.Clanovi
                            .IgnoreQueryFilters()
                            .Where(c => c.IsDeleted && c.DeletedAt < granica)
                            .ExecuteDeleteAsync(stoppingToken);

                        if (obrisano > 0)
                        {
                            logger.LogInformation("Trajno obrisano članova: {Broj}", obrisano);
                        }
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        logger.LogError(ex, "Greška pri pozadinskom čišćenju.");
                    }
                }
            }
        }
}
