using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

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

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 1x - Iniciante",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo e Mobilidade", 0,
                    ("Agachamento na Cadeira",2,10), ("Remada Sentada Pegada Neutra",2,10), ("Chest Press Convergente",2,10), ("Elevação de Joelho em Pé",2,10), ("Caminhada Calcanhar-Ponta",2,10), ("Alongamentos Gerais",2,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 2x - Iniciante",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força e Equilíbrio", 0,
                    ("Sentar e Levantar do Banco",2,10), ("Leg Press Leve",2,10), ("Puxada Alta na Máquina",2,10), ("Panturrilha Unilateral no Leg Press",2,10), ("Equilíbrio Unilateral Assistido",2,10)),
                b.Dia("B", "Mobilidade e Condicionamento", 1,
                    ("Agachamento Assistido",2,10), ("Supino Máquina",2,10), ("Remada Máquina Pegada Pronada",2,10), ("Marcha com Elevação de Joelhos",2,10), ("Caminhada Esteira",2,10), ("Alongamentos Gerais",2,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 3x - Iniciante",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força de Membros Inferiores", 0,
                    ("Sentar e Levantar do Banco",2,10), ("Leg Press Leve",2,10), ("Flexora Deitada",2,10), ("Panturrilha no Hack",2,10), ("Equilíbrio Unilateral Assistido",2,10)),
                b.Dia("B", "Força de Membros Superiores", 1,
                    ("Supino Máquina",2,10), ("Puxada Alta na Máquina",2,10), ("Desenvolvimento Máquina",2,10), ("Remada Sentada Pegada Neutra",2,10), ("Pallof Press",2,10)),
                b.Dia("C", "Mobilidade e Condicionamento", 2,
                    ("Agachamento na Cadeira",2,10), ("Marcha com Elevação de Joelhos",2,10), ("Caminhada Calcanhar-Ponta",2,10), ("Deslocamento Lateral Assistido",2,10), ("Alongamentos Gerais",2,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 4x - Iniciante",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força Inferior A", 0,
                    ("Sentar e Levantar do Banco",2,10), ("Leg Press Leve",2,10), ("Flexora Deitada",2,10), ("Panturrilha no Hack",2,10)),
                b.Dia("B", "Força Superior A", 1,
                    ("Supino Máquina",2,10), ("Puxada Alta na Máquina",2,10), ("Remada Máquina Pegada Pronada",2,10), ("Desenvolvimento Máquina",2,10)),
                b.Dia("C", "Equilíbrio e Mobilidade", 2,
                    ("Equilíbrio Unilateral Assistido",2,10), ("Caminhada Calcanhar-Ponta",2,10), ("Deslocamento Lateral Assistido",2,10), ("Circuito de Mobilidade Global",2,10)),
                b.Dia("D", "Força Mista B", 3,
                    ("Agachamento Assistido",2,10), ("Chest Press Convergente",2,10), ("Remada Sentada Pegada Neutra",2,10), ("Marcha com Elevação de Joelhos",2,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 5x - Iniciante",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores", 0,
                    ("Sentar e Levantar do Banco",2,10), ("Leg Press Leve",2,10), ("Flexora Deitada",2,10), ("Panturrilha no Hack",2,10)),
                b.Dia("B", "Superiores", 1,
                    ("Supino Máquina",2,10), ("Puxada Alta na Máquina",2,10), ("Desenvolvimento Máquina",2,10), ("Remada Máquina Pegada Pronada",2,10)),
                b.Dia("C", "Equilíbrio", 2,
                    ("Equilíbrio Unilateral Assistido",2,10), ("Caminhada Calcanhar-Ponta",2,10), ("Deslocamento Lateral Assistido",2,10)),
                b.Dia("D", "Mobilidade", 3,
                    ("Agachamento na Cadeira",2,10), ("Marcha com Elevação de Joelhos",2,10), ("Circuito de Mobilidade Global",2,10), ("Alongamentos Gerais",2,10)),
                b.Dia("E", "Corpo Todo", 4,
                    ("Agachamento Assistido",2,10), ("Chest Press Convergente",2,10), ("Remada Sentada Pegada Neutra",2,10), ("Caminhada Esteira",2,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 6x - Iniciante",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Iniciante,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força Inferior A", 0,
                    ("Sentar e Levantar do Banco",2,10), ("Leg Press Leve",2,10), ("Flexora Deitada",2,10)),
                b.Dia("B", "Força Superior A", 1,
                    ("Supino Máquina",2,10), ("Puxada Alta na Máquina",2,10), ("Remada Máquina Pegada Pronada",2,10)),
                b.Dia("C", "Equilíbrio e Core", 2,
                    ("Equilíbrio Unilateral Assistido",2,10), ("Pallof Press",2,10), ("Caminhada Calcanhar-Ponta",2,10)),
                b.Dia("D", "Força Inferior B", 3,
                    ("Agachamento Assistido",2,10), ("Elevação Pélvica na Máquina",2,10), ("Panturrilha no Hack",2,10)),
                b.Dia("E", "Força Superior B", 4,
                    ("Chest Press Convergente",2,10), ("Desenvolvimento Máquina",2,10), ("Remada Sentada Pegada Neutra",2,10)),
                b.Dia("F", "Mobilidade e Condicionamento", 5,
                    ("Marcha com Elevação de Joelhos",2,10), ("Deslocamento Lateral Assistido",2,10), ("Caminhada Esteira",2,10), ("Alongamentos Gerais",2,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 1x - Intermediario",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo e Mobilidade", 0,
                    ("Agachamento na Cadeira",3,12), ("Remada Sentada Pegada Neutra",3,12), ("Chest Press Convergente",3,12), ("Elevação de Joelho em Pé",3,12), ("Caminhada Calcanhar-Ponta",3,12), ("Alongamentos Gerais",3,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 2x - Intermediario",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força e Equilíbrio", 0,
                    ("Sentar e Levantar do Banco",3,12), ("Leg Press Leve",3,12), ("Puxada Alta na Máquina",3,12), ("Panturrilha Unilateral no Leg Press",3,12), ("Equilíbrio Unilateral Assistido",3,12)),
                b.Dia("B", "Mobilidade e Condicionamento", 1,
                    ("Agachamento Assistido",3,12), ("Supino Máquina",3,12), ("Remada Máquina Pegada Pronada",3,12), ("Marcha com Elevação de Joelhos",3,12), ("Caminhada Esteira",3,12), ("Alongamentos Gerais",3,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 3x - Intermediario",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força de Membros Inferiores", 0,
                    ("Sentar e Levantar do Banco",3,12), ("Leg Press Leve",3,12), ("Flexora Deitada",3,12), ("Panturrilha no Hack",3,12), ("Equilíbrio Unilateral Assistido",3,12)),
                b.Dia("B", "Força de Membros Superiores", 1,
                    ("Supino Máquina",3,12), ("Puxada Alta na Máquina",3,12), ("Desenvolvimento Máquina",3,12), ("Remada Sentada Pegada Neutra",3,12), ("Pallof Press",3,12)),
                b.Dia("C", "Mobilidade e Condicionamento", 2,
                    ("Agachamento na Cadeira",3,12), ("Marcha com Elevação de Joelhos",3,12), ("Caminhada Calcanhar-Ponta",3,12), ("Deslocamento Lateral Assistido",3,12), ("Alongamentos Gerais",3,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 4x - Intermediario",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força Inferior A", 0,
                    ("Sentar e Levantar do Banco",3,12), ("Leg Press Leve",3,12), ("Flexora Deitada",3,12), ("Panturrilha no Hack",3,12)),
                b.Dia("B", "Força Superior A", 1,
                    ("Supino Máquina",3,12), ("Puxada Alta na Máquina",3,12), ("Remada Máquina Pegada Pronada",3,12), ("Desenvolvimento Máquina",3,12)),
                b.Dia("C", "Equilíbrio e Mobilidade", 2,
                    ("Equilíbrio Unilateral Assistido",3,12), ("Caminhada Calcanhar-Ponta",3,12), ("Deslocamento Lateral Assistido",3,12), ("Circuito de Mobilidade Global",3,12)),
                b.Dia("D", "Força Mista B", 3,
                    ("Agachamento Assistido",3,12), ("Chest Press Convergente",3,12), ("Remada Sentada Pegada Neutra",3,12), ("Marcha com Elevação de Joelhos",3,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 5x - Intermediario",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores", 0,
                    ("Sentar e Levantar do Banco",3,12), ("Leg Press Leve",3,12), ("Flexora Deitada",3,12), ("Panturrilha no Hack",3,12)),
                b.Dia("B", "Superiores", 1,
                    ("Supino Máquina",3,12), ("Puxada Alta na Máquina",3,12), ("Desenvolvimento Máquina",3,12), ("Remada Máquina Pegada Pronada",3,12)),
                b.Dia("C", "Equilíbrio", 2,
                    ("Equilíbrio Unilateral Assistido",3,12), ("Caminhada Calcanhar-Ponta",3,12), ("Deslocamento Lateral Assistido",3,12)),
                b.Dia("D", "Mobilidade", 3,
                    ("Agachamento na Cadeira",3,12), ("Marcha com Elevação de Joelhos",3,12), ("Circuito de Mobilidade Global",3,12), ("Alongamentos Gerais",3,12)),
                b.Dia("E", "Corpo Todo", 4,
                    ("Agachamento Assistido",3,12), ("Chest Press Convergente",3,12), ("Remada Sentada Pegada Neutra",3,12), ("Caminhada Esteira",3,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 6x - Intermediario",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Intermediario,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força Inferior A", 0,
                    ("Sentar e Levantar do Banco",3,12), ("Leg Press Leve",3,12), ("Flexora Deitada",3,12)),
                b.Dia("B", "Força Superior A", 1,
                    ("Supino Máquina",3,12), ("Puxada Alta na Máquina",3,12), ("Remada Máquina Pegada Pronada",3,12)),
                b.Dia("C", "Equilíbrio e Core", 2,
                    ("Equilíbrio Unilateral Assistido",3,12), ("Pallof Press",3,12), ("Caminhada Calcanhar-Ponta",3,12)),
                b.Dia("D", "Força Inferior B", 3,
                    ("Agachamento Assistido",3,12), ("Elevação Pélvica na Máquina",3,12), ("Panturrilha no Hack",3,12)),
                b.Dia("E", "Força Superior B", 4,
                    ("Chest Press Convergente",3,12), ("Desenvolvimento Máquina",3,12), ("Remada Sentada Pegada Neutra",3,12)),
                b.Dia("F", "Mobilidade e Condicionamento", 5,
                    ("Marcha com Elevação de Joelhos",3,12), ("Deslocamento Lateral Assistido",3,12), ("Caminhada Esteira",3,12), ("Alongamentos Gerais",3,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 1x - Avancado",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo e Mobilidade", 0,
                    ("Agachamento na Cadeira",3,10), ("Remada Sentada Pegada Neutra",3,10), ("Chest Press Convergente",3,10), ("Elevação de Joelho em Pé",3,10), ("Caminhada Calcanhar-Ponta",3,10), ("Alongamentos Gerais",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 2x - Avancado",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força e Equilíbrio", 0,
                    ("Sentar e Levantar do Banco",3,10), ("Leg Press Leve",3,10), ("Puxada Alta na Máquina",3,10), ("Panturrilha Unilateral no Leg Press",3,10), ("Equilíbrio Unilateral Assistido",3,10)),
                b.Dia("B", "Mobilidade e Condicionamento", 1,
                    ("Agachamento Assistido",3,10), ("Supino Máquina",3,10), ("Remada Máquina Pegada Pronada",3,10), ("Marcha com Elevação de Joelhos",3,10), ("Caminhada Esteira",3,10), ("Alongamentos Gerais",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 3x - Avancado",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força de Membros Inferiores", 0,
                    ("Sentar e Levantar do Banco",3,10), ("Leg Press Leve",3,10), ("Flexora Deitada",3,10), ("Panturrilha no Hack",3,10), ("Equilíbrio Unilateral Assistido",3,10)),
                b.Dia("B", "Força de Membros Superiores", 1,
                    ("Supino Máquina",3,10), ("Puxada Alta na Máquina",3,10), ("Desenvolvimento Máquina",3,10), ("Remada Sentada Pegada Neutra",3,10), ("Pallof Press",3,10)),
                b.Dia("C", "Mobilidade e Condicionamento", 2,
                    ("Agachamento na Cadeira",3,10), ("Marcha com Elevação de Joelhos",3,10), ("Caminhada Calcanhar-Ponta",3,10), ("Deslocamento Lateral Assistido",3,10), ("Alongamentos Gerais",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 4x - Avancado",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força Inferior A", 0,
                    ("Sentar e Levantar do Banco",3,10), ("Leg Press Leve",3,10), ("Flexora Deitada",3,10), ("Panturrilha no Hack",3,10)),
                b.Dia("B", "Força Superior A", 1,
                    ("Supino Máquina",3,10), ("Puxada Alta na Máquina",3,10), ("Remada Máquina Pegada Pronada",3,10), ("Desenvolvimento Máquina",3,10)),
                b.Dia("C", "Equilíbrio e Mobilidade", 2,
                    ("Equilíbrio Unilateral Assistido",3,10), ("Caminhada Calcanhar-Ponta",3,10), ("Deslocamento Lateral Assistido",3,10), ("Circuito de Mobilidade Global",3,10)),
                b.Dia("D", "Força Mista B", 3,
                    ("Agachamento Assistido",3,10), ("Chest Press Convergente",3,10), ("Remada Sentada Pegada Neutra",3,10), ("Marcha com Elevação de Joelhos",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 5x - Avancado",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores", 0,
                    ("Sentar e Levantar do Banco",3,10), ("Leg Press Leve",3,10), ("Flexora Deitada",3,10), ("Panturrilha no Hack",3,10)),
                b.Dia("B", "Superiores", 1,
                    ("Supino Máquina",3,10), ("Puxada Alta na Máquina",3,10), ("Desenvolvimento Máquina",3,10), ("Remada Máquina Pegada Pronada",3,10)),
                b.Dia("C", "Equilíbrio", 2,
                    ("Equilíbrio Unilateral Assistido",3,10), ("Caminhada Calcanhar-Ponta",3,10), ("Deslocamento Lateral Assistido",3,10)),
                b.Dia("D", "Mobilidade", 3,
                    ("Agachamento na Cadeira",3,10), ("Marcha com Elevação de Joelhos",3,10), ("Circuito de Mobilidade Global",3,10), ("Alongamentos Gerais",3,10)),
                b.Dia("E", "Corpo Todo", 4,
                    ("Agachamento Assistido",3,10), ("Chest Press Convergente",3,10), ("Remada Sentada Pegada Neutra",3,10), ("Caminhada Esteira",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Idosos 6x - Avancado",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.EspecialIdosos,
            Nivel = NivelTreino.Avancado,
            Objetivo = null,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Força Inferior A", 0,
                    ("Sentar e Levantar do Banco",3,10), ("Leg Press Leve",3,10), ("Flexora Deitada",3,10)),
                b.Dia("B", "Força Superior A", 1,
                    ("Supino Máquina",3,10), ("Puxada Alta na Máquina",3,10), ("Remada Máquina Pegada Pronada",3,10)),
                b.Dia("C", "Equilíbrio e Core", 2,
                    ("Equilíbrio Unilateral Assistido",3,10), ("Pallof Press",3,10), ("Caminhada Calcanhar-Ponta",3,10)),
                b.Dia("D", "Força Inferior B", 3,
                    ("Agachamento Assistido",3,10), ("Elevação Pélvica na Máquina",3,10), ("Panturrilha no Hack",3,10)),
                b.Dia("E", "Força Superior B", 4,
                    ("Chest Press Convergente",3,10), ("Desenvolvimento Máquina",3,10), ("Remada Sentada Pegada Neutra",3,10)),
                b.Dia("F", "Mobilidade e Condicionamento", 5,
                    ("Marcha com Elevação de Joelhos",3,10), ("Deslocamento Lateral Assistido",3,10), ("Caminhada Esteira",3,10), ("Alongamentos Gerais",3,10)),
            }
        });


        return modelos;
    }
}