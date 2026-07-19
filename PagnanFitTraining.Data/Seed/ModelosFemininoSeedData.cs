using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

/// <summary>Treinos prontos da categoria Feminino.</summary>
public static class ModelosFemininoSeedData
{
    public static List<ModeloTreino> Obter(ModeloTreinoBuilder b)
    {
        var modelos = new List<ModeloTreino>();

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Livre",3,11), ("Leg Press 45°",3,11), ("Glúteo Máquina",3,12),
                    ("Puxada Frontal Aberta",3,11), ("Desenvolvimento Máquina",3,11), ("Tríceps Pulley Barra Reta",3,11),
                    ("Cadeira Abdutora",3,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "AB Feminino",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Pernas e Glúteos", 0,
                    ("Smith Machine Squat",3,11), ("Leg Press 45°",3,11), ("Cadeira Extensora",3,12),
                    ("Cadeira Abdutora",3,15), ("Glúteo Máquina",3,12), ("Panturrilha em Pé",3,15)),
                b.Dia("B", "Costas, Ombros e Braços", 1,
                    ("Puxada Frontal Aberta",3,11), ("Remada Baixa na Polia",3,11), ("Desenvolvimento Máquina",3,11),
                    ("Elevação Lateral",3,12), ("Rosca Direta",3,11), ("Tríceps Pulley Barra Reta",3,11)),
            }
        });

        // ===================== FEMININO / INICIANTE / FORÇA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "AB Força Feminino",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Pernas", 0,
                    ("Agachamento Livre",4,7), ("Leg Press 45°",4,7), ("Cadeira Extensora",4,8),
                    ("Cadeira Abdutora",4,10), ("Panturrilha em Pé",4,10)),
                b.Dia("B", "Superior", 1,
                    ("Puxada Frontal Aberta",4,7), ("Remada Baixa na Polia",4,7), ("Desenvolvimento com Barra",4,7),
                    ("Rosca Direta",4,7), ("Tríceps Pulley Barra Reta",4,7)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Força Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Livre",4,7), ("Leg Press 45°",4,7), ("Puxada Frontal Aberta",4,7),
                    ("Desenvolvimento com Barra",4,7), ("Glúteo Máquina",4,8), ("Tríceps Pulley Barra Reta",4,7)),
            }
        });

        // ===================== FEMININO / INICIANTE / RESISTÊNCIA MUSCULAR =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 3 voltas", 0,
                    ("Agachamento Livre",3,20), ("Leg Press 45°",3,20), ("Glúteo Máquina",3,20),
                    ("Puxada Frontal Aberta",3,20), ("Desenvolvimento com Barra",3,20), ("Abdominal no Solo",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Resistência Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Livre",3,20), ("Leg Press 45°",3,20), ("Glúteo Máquina",3,20),
                    ("Puxada Frontal Aberta",3,20), ("Desenvolvimento com Barra",3,20), ("Cadeira Abdutora",3,20)),
            }
        });

        // ===================== FEMININO / INICIANTE / EMAGRECIMENTO =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Emagrecimento Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo + Cardio (20min)", 0,
                    ("Agachamento Livre",3,15), ("Leg Press 45°",3,15), ("Glúteo Máquina",3,15),
                    ("Puxada Frontal Aberta",3,15), ("Desenvolvimento com Barra",3,15), ("Cadeira Abdutora",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Queima Calórica",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 4 voltas", 0,
                    ("Agachamento Livre",4,15), ("Afundo",4,12), ("Polichinelo",4,30),
                    ("Glúteo Máquina",4,15), ("Abdominal no Solo",4,20)),
            }
        });

        // ===================== FEMININO / INTERMEDIÁRIO / HIPERTROFIA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,11), ("Cadeira Extensora",4,12), ("Afundo",3,12),
                    ("Glúteo Máquina",4,12), ("Cadeira Abdutora",4,15)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10), ("Remada Baixa na Polia",3,11),
                    ("Pulldown na Polia",3,12), ("Rosca Direta",3,11), ("Rosca Martelo",3,12)),
                b.Dia("C", "Posterior, Ombros e Abdômen", 2,
                    ("Stiff",4,10), ("Mesa Flexora",4,12), ("Elevação Pélvica (Hip Thrust)",4,12),
                    ("Desenvolvimento com Barra",3,11), ("Elevação Lateral",3,12), ("Crunch Máquina",4,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Upper / Lower Feminino",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Upper", "Superiores", 0,
                    ("Puxada Frontal Aberta",4,10), ("Remada Baixa na Polia",4,10), ("Desenvolvimento com Barra",3,10),
                    ("Elevação Lateral",3,12), ("Rosca Direta",3,10), ("Tríceps Pulley Barra Reta",3,10)),
                b.Dia("Lower", "Inferiores", 1,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,10), ("Stiff",4,10), ("Cadeira Flexora",4,12),
                    ("Cadeira Abdutora",4,15), ("Elevação Pélvica (Hip Thrust)",4,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Glúteos e Pernas",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps", 0,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,10), ("Cadeira Extensora",4,10), ("Afundo",4,10)),
                b.Dia("B", "Posterior", 1,
                    ("Stiff",4,10), ("Cadeira Flexora",4,10), ("Terra Romeno",4,10), ("Panturrilha em Pé",4,10)),
                b.Dia("C", "Glúteos", 2,
                    ("Elevação Pélvica (Hip Thrust)",4,10), ("Glúteo Máquina",4,10), ("Cadeira Abdutora",4,10), ("Coice na Polia",4,10)),
            }
        });

        // ===================== FEMININO / INTERMEDIÁRIO / FORÇA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Força Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Livre",5,5), ("Leg Press 45°",5,5), ("Cadeira Extensora",5,5), ("Afundo",5,5),
                    ("Glúteo Máquina",5,5), ("Cadeira Abdutora",5,5)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",5,5), ("Remada Curvada com Barra",5,5), ("Remada Baixa na Polia",5,5),
                    ("Pulldown na Polia",5,5), ("Rosca Direta",5,5), ("Rosca Martelo",5,5)),
                b.Dia("C", "Posterior, Ombros e Abdômen", 2,
                    ("Stiff",5,5), ("Mesa Flexora",5,5), ("Elevação Pélvica (Hip Thrust)",5,5),
                    ("Desenvolvimento com Barra",5,5), ("Elevação Lateral",5,5), ("Crunch Máquina",5,5)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Upper / Lower Força Feminino",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Upper", "Superiores", 0,
                    ("Puxada Frontal Aberta",5,5), ("Remada Baixa na Polia",5,5), ("Desenvolvimento com Barra",5,5),
                    ("Elevação Lateral",5,5), ("Rosca Direta",5,5), ("Tríceps Pulley Barra Reta",5,5)),
                b.Dia("Lower", "Inferiores", 1,
                    ("Agachamento Livre",5,5), ("Leg Press 45°",5,5), ("Stiff",5,5), ("Cadeira Flexora",5,5),
                    ("Cadeira Abdutora",5,5), ("Elevação Pélvica (Hip Thrust)",5,5)),
            }
        });

        // ===================== FEMININO / INTERMEDIÁRIO / RESISTÊNCIA MUSCULAR =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Resistência Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Livre",3,20), ("Leg Press 45°",3,20), ("Cadeira Extensora",3,20), ("Afundo",3,20),
                    ("Glúteo Máquina",3,20), ("Cadeira Abdutora",3,20)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",3,20), ("Remada Curvada com Barra",3,20), ("Remada Baixa na Polia",3,20),
                    ("Pulldown na Polia",3,20), ("Rosca Direta",3,20), ("Rosca Martelo",3,20)),
                b.Dia("C", "Posterior, Ombros e Abdômen", 2,
                    ("Stiff",3,20), ("Mesa Flexora",3,20), ("Elevação Pélvica (Hip Thrust)",3,20),
                    ("Desenvolvimento com Barra",3,20), ("Elevação Lateral",3,20), ("Crunch Máquina",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Intermediário Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 4 voltas", 0,
                    ("Agachamento Livre",4,20), ("Afundo",4,15), ("Elevação Pélvica (Hip Thrust)",4,20),
                    ("Puxada Frontal Aberta",4,20), ("Desenvolvimento com Barra",4,20), ("Abdominal no Solo",4,20)),
            }
        });

        // ===================== FEMININO / INTERMEDIÁRIO / EMAGRECIMENTO =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Emagrecimento Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Livre",3,14), ("Leg Press 45°",3,14), ("Cadeira Extensora",3,14), ("Afundo",3,14),
                    ("Glúteo Máquina",3,14), ("Cadeira Abdutora",3,14)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",3,14), ("Remada Curvada com Barra",3,14), ("Remada Baixa na Polia",3,14),
                    ("Pulldown na Polia",3,14), ("Rosca Direta",3,14), ("Rosca Martelo",3,14)),
                b.Dia("C", "Posterior, Ombros e Abdômen + Cardio", 2,
                    ("Stiff",3,14), ("Mesa Flexora",3,14), ("Elevação Pélvica (Hip Thrust)",3,14),
                    ("Desenvolvimento com Barra",3,14), ("Elevação Lateral",3,14), ("Crunch Máquina",3,14)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Metabólico Feminino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 4 voltas", 0,
                    ("Agachamento Livre",4,15), ("Afundo",4,12), ("Elevação Pélvica (Hip Thrust)",4,15),
                    ("Burpee Adaptado",4,10), ("Abdominal no Solo",4,20)),
            }
        });

        // ===================== FEMININO / AVANÇADO / HIPERTROFIA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDE Feminino",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps", 0,
                    ("Agachamento Livre",5,8), ("Leg Press 45°",4,10), ("Hack Machine",4,10), ("Cadeira Extensora",4,12)),
                b.Dia("B", "Posterior", 1,
                    ("Stiff",5,8), ("Terra Romeno",4,10), ("Cadeira Flexora",4,12)),
                b.Dia("C", "Glúteos", 2,
                    ("Elevação Pélvica (Hip Thrust)",5,10), ("Glúteo Máquina",4,12), ("Cadeira Abdutora",4,15), ("Coice na Polia",4,12)),
                b.Dia("D", "Costas e Ombros", 3,
                    ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10), ("Desenvolvimento com Barra",4,10),
                    ("Elevação Lateral",4,12)),
                b.Dia("E", "Braços e Abdômen", 4,
                    ("Rosca Direta",4,10), ("Tríceps Pulley Barra Reta",4,10), ("Crunch Máquina",4,20), ("Prancha Clássica",4,45)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Feminino",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Inclinado",4,10), ("Desenvolvimento com Barra",4,10), ("Elevação Lateral",4,10), ("Tríceps Pulley Barra Reta",4,10)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10), ("Remada Baixa na Polia",4,10), ("Rosca Direta",4,10)),
                b.Dia("Legs", "Pernas e Glúteos", 2,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,10), ("Stiff",4,10), ("Elevação Pélvica (Hip Thrust)",4,10), ("Cadeira Abdutora",4,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Glúteos Premium",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Glúteo Máximo", 0,
                    ("Elevação Pélvica (Hip Thrust)",5,10), ("Glúteo Máquina",5,10), ("Coice na Polia",5,10), ("Agachamento Sumô",5,10)),
                b.Dia("B", "Glúteo Médio", 1,
                    ("Cadeira Abdutora",5,10), ("Caminhada Lateral com Elástico",5,10), ("Elevação Lateral de Perna",5,10), ("Glúteo Polia",5,10)),
                b.Dia("C", "Posterior e Glúteos", 2,
                    ("Stiff",5,10), ("Terra Romeno",5,10), ("Cadeira Flexora",5,10), ("Elevação Pélvica (Hip Thrust)",5,10)),
            }
        });

        // ===================== FEMININO / AVANÇADO / FORÇA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Força Feminino",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Inclinado",6,4), ("Desenvolvimento com Barra",6,4), ("Elevação Lateral",6,4), ("Tríceps Pulley Barra Reta",6,4)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",6,4), ("Remada Curvada com Barra",6,4), ("Remada Baixa na Polia",6,4), ("Rosca Direta",6,4)),
                b.Dia("Legs", "Pernas e Glúteos", 2,
                    ("Agachamento Livre",6,4), ("Leg Press 45°",6,4), ("Stiff",6,4), ("Elevação Pélvica (Hip Thrust)",6,4), ("Cadeira Abdutora",6,4)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDE Força Feminino",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps", 0,
                    ("Agachamento Livre",6,4), ("Leg Press 45°",6,4), ("Hack Machine",6,4), ("Cadeira Extensora",6,4)),
                b.Dia("B", "Posterior", 1,
                    ("Stiff",6,4), ("Terra Romeno",6,4), ("Cadeira Flexora",6,4)),
                b.Dia("C", "Glúteos", 2,
                    ("Elevação Pélvica (Hip Thrust)",6,4), ("Glúteo Máquina",6,4), ("Cadeira Abdutora",6,4), ("Coice na Polia",6,4)),
                b.Dia("D", "Costas e Ombros", 3,
                    ("Puxada Frontal Aberta",6,4), ("Remada Curvada com Barra",6,4), ("Desenvolvimento com Barra",6,4), ("Elevação Lateral",6,4)),
                b.Dia("E", "Braços e Abdômen", 4,
                    ("Rosca Direta",6,4), ("Tríceps Pulley Barra Reta",6,4), ("Crunch Máquina",6,4), ("Prancha Clássica",6,4)),
            }
        });

        // ===================== FEMININO / AVANÇADO / RESISTÊNCIA MUSCULAR =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Resistência Feminino",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Inclinado",4,20), ("Desenvolvimento com Barra",4,20), ("Elevação Lateral",4,20), ("Tríceps Pulley Barra Reta",4,20)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,20), ("Remada Curvada com Barra",4,20), ("Remada Baixa na Polia",4,20), ("Rosca Direta",4,20)),
                b.Dia("Legs", "Pernas e Glúteos", 2,
                    ("Agachamento Livre",4,20), ("Leg Press 45°",4,20), ("Stiff",4,20), ("Elevação Pélvica (Hip Thrust)",4,20), ("Cadeira Abdutora",4,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDE Resistência Feminino",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps", 0,
                    ("Agachamento Livre",4,20), ("Leg Press 45°",4,20), ("Hack Machine",4,20), ("Cadeira Extensora",4,20)),
                b.Dia("B", "Posterior", 1,
                    ("Stiff",4,20), ("Terra Romeno",4,20), ("Cadeira Flexora",4,20)),
                b.Dia("C", "Glúteos", 2,
                    ("Elevação Pélvica (Hip Thrust)",4,20), ("Glúteo Máquina",4,20), ("Cadeira Abdutora",4,20), ("Coice na Polia",4,20)),
                b.Dia("D", "Costas e Ombros", 3,
                    ("Puxada Frontal Aberta",4,20), ("Remada Curvada com Barra",4,20), ("Desenvolvimento com Barra",4,20), ("Elevação Lateral",4,20)),
                b.Dia("E", "Braços e Abdômen", 4,
                    ("Rosca Direta",4,20), ("Tríceps Pulley Barra Reta",4,20), ("Crunch Máquina",4,20), ("Prancha Clássica",4,20)),
            }
        });

        // ===================== FEMININO / AVANÇADO / EMAGRECIMENTO =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Emagrecimento Feminino",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps + Cardio", 0,
                    ("Supino Inclinado",4,15), ("Desenvolvimento com Barra",4,15), ("Elevação Lateral",4,15), ("Tríceps Pulley Barra Reta",4,15)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,15), ("Remada Curvada com Barra",4,15), ("Remada Baixa na Polia",4,15), ("Rosca Direta",4,15)),
                b.Dia("Legs", "Pernas e Glúteos", 2,
                    ("Agachamento Livre",4,15), ("Leg Press 45°",4,15), ("Stiff",4,15), ("Elevação Pélvica (Hip Thrust)",4,15), ("Cadeira Abdutora",4,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            // Estrutura espelhada do ABCDEF masculino, adaptada com os exercícios femininos já usados nos outros templates.
            Nome = "ABCDEF Feminino",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps", 0,
                    ("Agachamento Livre",4,14), ("Leg Press 45°",4,14), ("Hack Machine",4,14), ("Cadeira Extensora",4,14)),
                b.Dia("B", "Posterior", 1,
                    ("Stiff",4,14), ("Cadeira Flexora",4,14), ("Terra Romeno",4,14)),
                b.Dia("C", "Glúteos", 2,
                    ("Elevação Pélvica (Hip Thrust)",4,14), ("Glúteo Máquina",4,14), ("Cadeira Abdutora",4,14), ("Coice na Polia",4,14)),
                b.Dia("D", "Costas", 3,
                    ("Puxada Frontal Aberta",4,14), ("Remada Curvada com Barra",4,14), ("Remada Baixa na Polia",4,14)),
                b.Dia("E", "Ombros", 4,
                    ("Desenvolvimento com Barra",4,14), ("Elevação Lateral",4,14), ("Crucifixo Invertido",4,14)),
                b.Dia("F", "Braços e Abdômen + Cardio", 5,
                    ("Rosca Direta",4,14), ("Tríceps Pulley Barra Reta",4,14), ("Crunch Máquina",4,14), ("Prancha Clássica",4,14)),
            }
        });


        return modelos;
    }
}
