using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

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

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 1x - Iniciante - Hipertrofia",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Chest Press Convergente",2,12), ("Puxada Triângulo",2,12), ("Agachamento Goblet",2,12), ("Leg Press Horizontal",2,12), ("Flexora Deitada",2,12), ("Pallof Press",2,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 2x - Iniciante - Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores e Glúteos", 0,
                    ("Agachamento Goblet",3,6), ("Leg Press Horizontal",3,6), ("Flexora Deitada",3,6), ("Elevação Pélvica na Máquina",3,6), ("Abdução de Quadril na Máquina",3,6)),
                b.Dia("B", "Superiores e Core", 1,
                    ("Chest Press Convergente",3,6), ("Puxada Triângulo",3,6), ("Desenvolvimento Arnold na Máquina",3,6), ("Rosca Bayesian na Polia",3,6), ("Tríceps Barra V",3,6), ("Crunch na Polia Alta",3,6), ("Pallof Press",3,6)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 3x - Iniciante - Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Goblet",3,15), ("Leg Press Horizontal",3,15), ("Passada Reversa",3,15), ("Elevação Pélvica na Máquina",3,15), ("Abdução de Quadril na Máquina",3,15)),
                b.Dia("B", "Costas, Ombros e Bíceps", 1,
                    ("Puxada Triângulo",3,15), ("Remada Máquina Pegada Pronada",3,15), ("Elevação Lateral com Halteres Sentado",3,15), ("Rosca Bayesian na Polia",3,15)),
                b.Dia("C", "Posterior, Peito e Tríceps", 2,
                    ("Flexora Deitada",3,15), ("Levantamento Terra com Pernas Semirrígidas",3,15), ("Chest Press Convergente",3,15), ("Tríceps Barra V",3,15), ("Crunch na Polia Alta",3,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 4x - Iniciante - Emagrecimento",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",2,15), ("Puxada Triângulo",2,15), ("Desenvolvimento Arnold na Máquina",2,15), ("Rosca Bayesian na Polia",2,15), ("Tríceps Barra V",2,15)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",2,15), ("Leg Press Horizontal",2,15), ("Flexora Deitada",2,15), ("Elevação Pélvica na Máquina",2,15), ("Abdução de Quadril na Máquina",2,15)),
                b.Dia("C", "Upper B", 2,
                    ("Supino com Halteres Neutro",2,15), ("Remada Serrote com Halter",2,15), ("Elevação Lateral Inclinado",2,15), ("Rosca Scott com Halteres",2,15), ("Tríceps Unilateral na Polia",2,15)),
                b.Dia("D", "Lower B", 3,
                    ("Hack Squat Invertido",2,15), ("Passada Reversa",2,15), ("Nordic Curl",2,15), ("Hip Thrust Unilateral",2,15), ("Caminhada Monster Walk",2,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 5x - Iniciante - Hipertrofia",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",2,12), ("Puxada Triângulo",2,12), ("Desenvolvimento Arnold na Máquina",2,12), ("Rosca Bayesian na Polia",2,12), ("Tríceps Barra V",2,12)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",2,12), ("Leg Press Horizontal",2,12), ("Flexora Deitada",2,12), ("Elevação Pélvica na Máquina",2,12), ("Abdução de Quadril na Máquina",2,12)),
                b.Dia("C", "Glúteos e Posterior", 2,
                    ("Elevação Pélvica na Máquina",2,12), ("Hip Thrust Unilateral",2,12), ("Flexora Unilateral Deitada",2,12), ("Pull Through na Polia",2,12), ("Abdução de Quadril no Cabo",2,12)),
                b.Dia("D", "Upper B", 3,
                    ("Supino com Halteres Neutro",2,12), ("Remada Serrote com Halter",2,12), ("Desenvolvimento Landmine",2,12), ("Rosca Martelo no Cabo",2,12), ("Extensão de Tríceps no Cabo Cruzado",2,12)),
                b.Dia("E", "Full Body e Core", 4,
                    ("Agachamento com Passada Reversa",2,12), ("Chest Press Convergente",2,12), ("Puxada Alta na Máquina",2,12), ("Crunch na Polia Alta",2,12), ("Pallof Press",2,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 6x - Iniciante - Hipertrofia",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Push A", 0,
                    ("Chest Press Convergente",2,12), ("Supino com Halteres Neutro",2,12), ("Desenvolvimento Arnold na Máquina",2,12), ("Tríceps Barra V",2,12)),
                b.Dia("B", "Pull A", 1,
                    ("Puxada Triângulo",2,12), ("Remada Máquina Pegada Pronada",2,12), ("Rosca Bayesian na Polia",2,12), ("Rosca Martelo no Cabo",2,12)),
                b.Dia("C", "Legs A", 2,
                    ("Agachamento Goblet",2,12), ("Leg Press Horizontal",2,12), ("Flexora Deitada",2,12), ("Elevação Pélvica na Máquina",2,12)),
                b.Dia("D", "Push B", 3,
                    ("Crucifixo com Halteres no Banco Reto",2,12), ("Desenvolvimento Landmine",2,12), ("Elevação Lateral Inclinado",2,12), ("Tríceps Unilateral na Polia",2,12)),
                b.Dia("E", "Pull B", 4,
                    ("Puxada Alta na Máquina",2,12), ("Pullover na Máquina",2,12), ("Remada Serrote com Halter",2,12), ("Rosca Scott com Halteres",2,12)),
                b.Dia("F", "Legs B", 5,
                    ("Hack Squat Invertido",2,12), ("Passada Reversa",2,12), ("Nordic Curl",2,12), ("Hip Thrust Unilateral",2,12), ("Caminhada Monster Walk",2,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 1x - Intermediario - Hipertrofia",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Chest Press Convergente",3,10), ("Puxada Triângulo",3,10), ("Agachamento Goblet",3,10), ("Leg Press Horizontal",3,10), ("Flexora Deitada",3,10), ("Pallof Press",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 2x - Intermediario - Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores e Glúteos", 0,
                    ("Agachamento Goblet",4,5), ("Leg Press Horizontal",4,5), ("Flexora Deitada",4,5), ("Elevação Pélvica na Máquina",4,5), ("Abdução de Quadril na Máquina",4,5)),
                b.Dia("B", "Superiores e Core", 1,
                    ("Chest Press Convergente",4,5), ("Puxada Triângulo",4,5), ("Desenvolvimento Arnold na Máquina",4,5), ("Rosca Bayesian na Polia",4,5), ("Tríceps Barra V",4,5), ("Crunch na Polia Alta",4,5), ("Pallof Press",4,5)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 3x - Intermediario - Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Goblet",4,14), ("Leg Press Horizontal",4,14), ("Passada Reversa",4,14), ("Elevação Pélvica na Máquina",4,14), ("Abdução de Quadril na Máquina",4,14)),
                b.Dia("B", "Costas, Ombros e Bíceps", 1,
                    ("Puxada Triângulo",4,14), ("Remada Máquina Pegada Pronada",4,14), ("Elevação Lateral com Halteres Sentado",4,14), ("Rosca Bayesian na Polia",4,14)),
                b.Dia("C", "Posterior, Peito e Tríceps", 2,
                    ("Flexora Deitada",4,14), ("Levantamento Terra com Pernas Semirrígidas",4,14), ("Chest Press Convergente",4,14), ("Tríceps Barra V",4,14), ("Crunch na Polia Alta",4,14)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 4x - Intermediario - Emagrecimento",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",3,14), ("Puxada Triângulo",3,14), ("Desenvolvimento Arnold na Máquina",3,14), ("Rosca Bayesian na Polia",3,14), ("Tríceps Barra V",3,14)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",3,14), ("Leg Press Horizontal",3,14), ("Flexora Deitada",3,14), ("Elevação Pélvica na Máquina",3,14), ("Abdução de Quadril na Máquina",3,14)),
                b.Dia("C", "Upper B", 2,
                    ("Supino com Halteres Neutro",3,14), ("Remada Serrote com Halter",3,14), ("Elevação Lateral Inclinado",3,14), ("Rosca Scott com Halteres",3,14), ("Tríceps Unilateral na Polia",3,14)),
                b.Dia("D", "Lower B", 3,
                    ("Hack Squat Invertido",3,14), ("Passada Reversa",3,14), ("Nordic Curl",3,14), ("Hip Thrust Unilateral",3,14), ("Caminhada Monster Walk",3,14)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 5x - Intermediario - Hipertrofia",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",3,10), ("Puxada Triângulo",3,10), ("Desenvolvimento Arnold na Máquina",3,10), ("Rosca Bayesian na Polia",3,10), ("Tríceps Barra V",3,10)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",3,10), ("Leg Press Horizontal",3,10), ("Flexora Deitada",3,10), ("Elevação Pélvica na Máquina",3,10), ("Abdução de Quadril na Máquina",3,10)),
                b.Dia("C", "Glúteos e Posterior", 2,
                    ("Elevação Pélvica na Máquina",3,10), ("Hip Thrust Unilateral",3,10), ("Flexora Unilateral Deitada",3,10), ("Pull Through na Polia",3,10), ("Abdução de Quadril no Cabo",3,10)),
                b.Dia("D", "Upper B", 3,
                    ("Supino com Halteres Neutro",3,10), ("Remada Serrote com Halter",3,10), ("Desenvolvimento Landmine",3,10), ("Rosca Martelo no Cabo",3,10), ("Extensão de Tríceps no Cabo Cruzado",3,10)),
                b.Dia("E", "Full Body e Core", 4,
                    ("Agachamento com Passada Reversa",3,10), ("Chest Press Convergente",3,10), ("Puxada Alta na Máquina",3,10), ("Crunch na Polia Alta",3,10), ("Pallof Press",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 6x - Intermediario - Hipertrofia",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Push A", 0,
                    ("Chest Press Convergente",3,10), ("Supino com Halteres Neutro",3,10), ("Desenvolvimento Arnold na Máquina",3,10), ("Tríceps Barra V",3,10)),
                b.Dia("B", "Pull A", 1,
                    ("Puxada Triângulo",3,10), ("Remada Máquina Pegada Pronada",3,10), ("Rosca Bayesian na Polia",3,10), ("Rosca Martelo no Cabo",3,10)),
                b.Dia("C", "Legs A", 2,
                    ("Agachamento Goblet",3,10), ("Leg Press Horizontal",3,10), ("Flexora Deitada",3,10), ("Elevação Pélvica na Máquina",3,10)),
                b.Dia("D", "Push B", 3,
                    ("Crucifixo com Halteres no Banco Reto",3,10), ("Desenvolvimento Landmine",3,10), ("Elevação Lateral Inclinado",3,10), ("Tríceps Unilateral na Polia",3,10)),
                b.Dia("E", "Pull B", 4,
                    ("Puxada Alta na Máquina",3,10), ("Pullover na Máquina",3,10), ("Remada Serrote com Halter",3,10), ("Rosca Scott com Halteres",3,10)),
                b.Dia("F", "Legs B", 5,
                    ("Hack Squat Invertido",3,10), ("Passada Reversa",3,10), ("Nordic Curl",3,10), ("Hip Thrust Unilateral",3,10), ("Caminhada Monster Walk",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 1x - Avancado - Hipertrofia",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Chest Press Convergente",4,8), ("Puxada Triângulo",4,8), ("Agachamento Goblet",4,8), ("Leg Press Horizontal",4,8), ("Flexora Deitada",4,8), ("Pallof Press",4,8)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 2x - Avancado - Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores e Glúteos", 0,
                    ("Agachamento Goblet",5,4), ("Leg Press Horizontal",5,4), ("Flexora Deitada",5,4), ("Elevação Pélvica na Máquina",5,4), ("Abdução de Quadril na Máquina",5,4)),
                b.Dia("B", "Superiores e Core", 1,
                    ("Chest Press Convergente",5,4), ("Puxada Triângulo",5,4), ("Desenvolvimento Arnold na Máquina",5,4), ("Rosca Bayesian na Polia",5,4), ("Tríceps Barra V",5,4), ("Crunch na Polia Alta",5,4), ("Pallof Press",5,4)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 3x - Avancado - Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Quadríceps e Glúteos", 0,
                    ("Agachamento Goblet",5,12), ("Leg Press Horizontal",5,12), ("Passada Reversa",5,12), ("Elevação Pélvica na Máquina",5,12), ("Abdução de Quadril na Máquina",5,12)),
                b.Dia("B", "Costas, Ombros e Bíceps", 1,
                    ("Puxada Triângulo",5,12), ("Remada Máquina Pegada Pronada",5,12), ("Elevação Lateral com Halteres Sentado",5,12), ("Rosca Bayesian na Polia",5,12)),
                b.Dia("C", "Posterior, Peito e Tríceps", 2,
                    ("Flexora Deitada",5,12), ("Levantamento Terra com Pernas Semirrígidas",5,12), ("Chest Press Convergente",5,12), ("Tríceps Barra V",5,12), ("Crunch na Polia Alta",5,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 4x - Avancado - Emagrecimento",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",4,12), ("Puxada Triângulo",4,12), ("Desenvolvimento Arnold na Máquina",4,12), ("Rosca Bayesian na Polia",4,12), ("Tríceps Barra V",4,12)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",4,12), ("Leg Press Horizontal",4,12), ("Flexora Deitada",4,12), ("Elevação Pélvica na Máquina",4,12), ("Abdução de Quadril na Máquina",4,12)),
                b.Dia("C", "Upper B", 2,
                    ("Supino com Halteres Neutro",4,12), ("Remada Serrote com Halter",4,12), ("Elevação Lateral Inclinado",4,12), ("Rosca Scott com Halteres",4,12), ("Tríceps Unilateral na Polia",4,12)),
                b.Dia("D", "Lower B", 3,
                    ("Hack Squat Invertido",4,12), ("Passada Reversa",4,12), ("Nordic Curl",4,12), ("Hip Thrust Unilateral",4,12), ("Caminhada Monster Walk",4,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 5x - Avancado - Hipertrofia",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",4,8), ("Puxada Triângulo",4,8), ("Desenvolvimento Arnold na Máquina",4,8), ("Rosca Bayesian na Polia",4,8), ("Tríceps Barra V",4,8)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",4,8), ("Leg Press Horizontal",4,8), ("Flexora Deitada",4,8), ("Elevação Pélvica na Máquina",4,8), ("Abdução de Quadril na Máquina",4,8)),
                b.Dia("C", "Glúteos e Posterior", 2,
                    ("Elevação Pélvica na Máquina",4,8), ("Hip Thrust Unilateral",4,8), ("Flexora Unilateral Deitada",4,8), ("Pull Through na Polia",4,8), ("Abdução de Quadril no Cabo",4,8)),
                b.Dia("D", "Upper B", 3,
                    ("Supino com Halteres Neutro",4,8), ("Remada Serrote com Halter",4,8), ("Desenvolvimento Landmine",4,8), ("Rosca Martelo no Cabo",4,8), ("Extensão de Tríceps no Cabo Cruzado",4,8)),
                b.Dia("E", "Full Body e Core", 4,
                    ("Agachamento com Passada Reversa",4,8), ("Chest Press Convergente",4,8), ("Puxada Alta na Máquina",4,8), ("Crunch na Polia Alta",4,8), ("Pallof Press",4,8)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Feminino 6x - Avancado - Hipertrofia",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Feminino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Push A", 0,
                    ("Chest Press Convergente",4,8), ("Supino com Halteres Neutro",4,8), ("Desenvolvimento Arnold na Máquina",4,8), ("Tríceps Barra V",4,8)),
                b.Dia("B", "Pull A", 1,
                    ("Puxada Triângulo",4,8), ("Remada Máquina Pegada Pronada",4,8), ("Rosca Bayesian na Polia",4,8), ("Rosca Martelo no Cabo",4,8)),
                b.Dia("C", "Legs A", 2,
                    ("Agachamento Goblet",4,8), ("Leg Press Horizontal",4,8), ("Flexora Deitada",4,8), ("Elevação Pélvica na Máquina",4,8)),
                b.Dia("D", "Push B", 3,
                    ("Crucifixo com Halteres no Banco Reto",4,8), ("Desenvolvimento Landmine",4,8), ("Elevação Lateral Inclinado",4,8), ("Tríceps Unilateral na Polia",4,8)),
                b.Dia("E", "Pull B", 4,
                    ("Puxada Alta na Máquina",4,8), ("Pullover na Máquina",4,8), ("Remada Serrote com Halter",4,8), ("Rosca Scott com Halteres",4,8)),
                b.Dia("F", "Legs B", 5,
                    ("Hack Squat Invertido",4,8), ("Passada Reversa",4,8), ("Nordic Curl",4,8), ("Hip Thrust Unilateral",4,8), ("Caminhada Monster Walk",4,8)),
            }
        });
        return modelos;
    }
}