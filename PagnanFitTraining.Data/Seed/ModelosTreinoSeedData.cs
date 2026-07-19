using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

public static class ModelosTreinoSeedData
{
    public static List<ModeloTreino> Obter(Dictionary<string, int> idsPorNome)
    {
        var builder = new ModeloTreinoBuilder(idsPorNome);

        var modelos = new List<ModeloTreino>();
        modelos.AddRange(ModelosMasculinoSeedData.Obter(builder));
        modelos.AddRange(ModelosFemininoSeedData.Obter(builder));
        modelos.AddRange(ModelosIdososSeedData.Obter(builder));

        return modelos;
    }
}
