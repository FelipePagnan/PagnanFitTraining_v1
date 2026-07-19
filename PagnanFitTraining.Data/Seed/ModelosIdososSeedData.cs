using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

/// <summary>Treinos prontos da categoria Treinos Especiais (Idosos).</summary>
public static class ModelosIdososSeedData
{
    public static List<ModeloTreino> Obter(ModeloTreinoBuilder b)
    {
        var modelos = new List<ModeloTreino>();


        modelos.Add(new ModeloTreino
        {
            Nome = "Adaptação Funcional",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Leg Press Leve",2,14), ("Remada Sentada Pegada Neutra",2,14), ("Supino Máquina",2,14),
                    ("Desenvolvimento Máquina",2,14), ("Panturrilha Sentado",2,15), ("Caminhada Esteira",1,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Mobilidade e Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Sentar e Levantar do Banco",3,10), ("Leg Press 45°",3,12), ("Puxada Frontal Aberta",3,12),
                    ("Desenvolvimento Máquina",3,12), ("Elevação de Joelho em Pé",3,12), ("Alongamentos Gerais",1,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Força e Equilíbrio",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Leg Press 45°",3,11), ("Remada Baixa na Polia",3,11), ("Supino Máquina",3,11),
                    ("Desenvolvimento Máquina",3,11), ("Panturrilha Sentado",3,15), ("Equilíbrio Unilateral Assistido",3,30)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 3 voltas", 0,
                    ("Leg Press 45°",3,15), ("Puxada Frontal Aberta",3,15), ("Supino Máquina",3,15),
                    ("Desenvolvimento Máquina",3,15), ("Panturrilha Sentado",3,20), ("Caminhada Esteira",1,3)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Condicionamento Completo",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Leg Press 45°",4,11), ("Remada Baixa na Polia",4,11), ("Supino Máquina",4,11),
                    ("Desenvolvimento Máquina",4,11), ("Cadeira Flexora",3,12), ("Panturrilha Sentado",4,15),
                    ("Caminhada Inclinada",1,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Força Avançada para Idosos",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Assistido",4,9), ("Leg Press 45°",4,9), ("Remada Baixa na Polia",4,9),
                    ("Supino Máquina",4,9), ("Desenvolvimento Máquina",4,9), ("Panturrilha Sentado",4,12),
                    ("Exercícios de Equilíbrio Dinâmico",3,45)),
            }
        });


        return modelos;
    }
}
