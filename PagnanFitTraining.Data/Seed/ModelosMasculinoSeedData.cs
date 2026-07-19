using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

/// <summary>Treinos prontos da categoria Masculino.</summary>
public static class ModelosMasculinoSeedData
{
    public static List<ModeloTreino> Obter(ModeloTreinoBuilder b)
    {
        var modelos = new List<ModeloTreino>();

        // ===================== MASCULINO / INICIANTE / HIPERTROFIA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Livre",3,11), ("Supino Máquina",3,11), ("Puxada Frontal Aberta",3,11),
                    ("Desenvolvimento com Barra",3,11), ("Rosca Direta",3,11), ("Tríceps Pulley Barra Reta",3,11),
                    ("Crunch Máquina",3,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "AB",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito, Ombros e Tríceps", 0,
                    ("Supino Máquina",3,11), ("Supino Inclinado Máquina",3,11), ("Crucifixo Máquina (Peck Deck)",3,11),
                    ("Desenvolvimento com Barra",3,11), ("Elevação Lateral",3,12), ("Tríceps Pulley Barra Reta",3,11),
                    ("Tríceps Francês",3,11)),
                b.Dia("B", "Costas, Bíceps e Pernas", 1,
                    ("Puxada Frontal Aberta",3,11), ("Remada Baixa na Polia",3,11), ("Rosca Direta",3,11),
                    ("Rosca Alternada",3,11), ("Leg Press 45°",3,11), ("Cadeira Extensora",3,12),
                    ("Panturrilha Sentado",3,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Básico",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Supino Máquina",3,11), ("Supino Inclinado Máquina",3,11), ("Crucifixo Máquina (Peck Deck)",3,12),
                    ("Crossover",3,12), ("Tríceps Pulley Barra Reta",3,11), ("Tríceps Francês",3,11)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",3,11), ("Remada Baixa na Polia",3,11), ("Remada Articulada na Máquina",3,11),
                    ("Pulldown na Polia",3,12), ("Rosca Direta",3,11), ("Rosca Martelo",3,11)),
                b.Dia("C", "Pernas e Ombros", 2,
                    ("Smith Machine Squat",3,11), ("Leg Press 45°",3,11), ("Cadeira Extensora",3,12),
                    ("Mesa Flexora",3,12), ("Desenvolvimento com Barra",3,11), ("Elevação Lateral",3,12),
                    ("Panturrilha Sentado",3,15)),
            }
        });

        // ===================== MASCULINO / INICIANTE / FORÇA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Força",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Livre",4,7), ("Supino Máquina",4,7), ("Puxada Frontal Aberta",4,7),
                    ("Desenvolvimento com Barra",4,7), ("Rosca Direta",4,7), ("Tríceps Pulley Barra Reta",4,7)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "AB Força",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito, Ombros e Tríceps", 0,
                    ("Supino Máquina",4,7), ("Supino Inclinado Máquina",4,7), ("Desenvolvimento com Barra",4,7),
                    ("Elevação Lateral",4,8), ("Tríceps Pulley Barra Reta",4,7)),
                b.Dia("B", "Costas e Pernas", 1,
                    ("Puxada Frontal Aberta",4,7), ("Remada Baixa na Polia",4,7), ("Rosca Direta",4,7),
                    ("Leg Press 45°",4,7), ("Cadeira Extensora",4,8)),
            }
        });

        // ===================== MASCULINO / INICIANTE / RESISTÊNCIA MUSCULAR =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Resistência",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Agachamento Livre",3,20), ("Supino Máquina",3,20), ("Puxada Frontal Aberta",3,20),
                    ("Desenvolvimento com Barra",3,20), ("Rosca Direta",3,20), ("Tríceps Pulley Barra Reta",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Masculino",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 3 voltas", 0,
                    ("Agachamento Livre",3,18), ("Flexão de Braço",3,18), ("Puxada Frontal Aberta",3,18),
                    ("Remada Baixa na Polia",3,18), ("Desenvolvimento com Barra",3,18), ("Rosca Direta",3,18),
                    ("Abdominal no Solo",3,18)),
            }
        });

        // ===================== MASCULINO / INICIANTE / EMAGRECIMENTO =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Full Body Emagrecimento",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo + Cardio (20min)", 0,
                    ("Agachamento Livre",3,15), ("Supino Máquina",3,15), ("Puxada Frontal Aberta",3,15),
                    ("Desenvolvimento com Barra",3,15), ("Rosca Direta",3,15), ("Tríceps Pulley Barra Reta",3,15),
                    ("Crunch Máquina",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Metabólico",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 4 voltas", 0,
                    ("Agachamento Livre",4,15), ("Flexão de Braço",4,15), ("Remada Baixa na Polia",4,15),
                    ("Desenvolvimento com Barra",4,15), ("Corrida Estacionária",4,15), ("Abdominal no Solo",4,15)),
            }
        });

        // ===================== MASCULINO / INTERMEDIÁRIO / HIPERTROFIA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Supino Reto",4,10), ("Supino Inclinado",4,10), ("Crossover",3,11), ("Crucifixo Máquina (Peck Deck)",3,11),
                    ("Tríceps Pulley Barra Reta",4,11), ("Tríceps Testa",3,11), ("Tríceps Pulley Corda",3,12)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10), ("Remada Baixa na Polia",3,11),
                    ("Pulldown na Polia",3,11), ("Rosca Direta",4,11), ("Rosca Scott",3,11), ("Rosca Martelo",3,12)),
                b.Dia("C", "Pernas e Ombros", 2,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,11), ("Stiff",3,11), ("Cadeira Extensora",3,12),
                    ("Desenvolvimento com Barra",4,11), ("Elevação Lateral",3,12), ("Panturrilha em Pé",4,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC 2x",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Supino Reto",4,10), ("Supino Inclinado",4,10), ("Crossover",3,11), ("Crucifixo Máquina (Peck Deck)",3,11),
                    ("Tríceps Pulley Barra Reta",4,11), ("Tríceps Testa",3,11), ("Tríceps Pulley Corda",3,12)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10), ("Remada Baixa na Polia",3,11),
                    ("Pulldown na Polia",3,11), ("Rosca Direta",4,11), ("Rosca Scott",3,11), ("Rosca Martelo",3,12)),
                b.Dia("C", "Pernas e Ombros", 2,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,11), ("Stiff",3,11), ("Cadeira Extensora",3,12),
                    ("Desenvolvimento com Barra",4,11), ("Elevação Lateral",3,12), ("Panturrilha em Pé",4,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Upper / Lower",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Upper", "Superiores", 0,
                    ("Supino Reto",4,10), ("Puxada Frontal Aberta",4,10), ("Remada Baixa na Polia",3,11),
                    ("Desenvolvimento com Barra",3,11), ("Rosca Direta",3,11), ("Tríceps Pulley Barra Reta",3,11)),
                b.Dia("Lower", "Inferiores", 1,
                    ("Agachamento Livre",4,10), ("Leg Press 45°",4,11), ("Stiff",4,11), ("Cadeira Extensora",3,12),
                    ("Cadeira Flexora",3,12), ("Panturrilha em Pé",4,15)),
            }
        });

        // ===================== MASCULINO / INTERMEDIÁRIO / FORÇA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "Upper / Lower Força",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Upper", "Superiores", 0,
                    ("Supino Reto",5,5), ("Barra Fixa Assistida",5,5), ("Remada Curvada com Barra",5,5),
                    ("Desenvolvimento com Barra",5,5), ("Rosca Direta",4,6), ("Tríceps Testa",4,6)),
                b.Dia("Lower", "Inferiores", 1,
                    ("Agachamento Livre",5,5), ("Leg Press 45°",5,6), ("Terra Romeno",5,5), ("Cadeira Extensora",4,8),
                    ("Cadeira Flexora",4,8), ("Panturrilha em Pé",4,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Força",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Supino Reto",5,5), ("Supino Inclinado",5,5), ("Paralelas Assistidas",4,6),
                    ("Tríceps Testa",4,6), ("Tríceps Pulley Barra Reta",4,6)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Barra Fixa Assistida",5,5), ("Remada Curvada com Barra",5,5), ("Remada Baixa na Polia",4,6),
                    ("Rosca Direta",4,6), ("Rosca Scott",4,6)),
                b.Dia("C", "Pernas e Ombros", 2,
                    ("Agachamento Livre",5,5), ("Leg Press 45°",5,6), ("Terra Romeno",4,6),
                    ("Desenvolvimento com Barra",5,5), ("Elevação Lateral",4,8)),
            }
        });

        // ===================== MASCULINO / INTERMEDIÁRIO / RESISTÊNCIA MUSCULAR =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Resistência",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Supino Reto",3,20), ("Supino Inclinado",3,20), ("Crossover",3,20),
                    ("Tríceps Pulley Barra Reta",3,20), ("Tríceps Pulley Corda",3,20)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",3,20), ("Remada Baixa na Polia",3,20), ("Pulldown na Polia",3,20),
                    ("Rosca Direta",3,20), ("Rosca Martelo",3,20)),
                b.Dia("C", "Pernas e Ombros", 2,
                    ("Agachamento Livre",3,20), ("Leg Press 45°",3,20), ("Cadeira Extensora",3,20),
                    ("Desenvolvimento com Barra",3,20), ("Elevação Lateral",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Upper / Lower Resistência",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Upper", "Superiores", 0,
                    ("Supino Reto",3,20), ("Puxada Frontal Aberta",3,20), ("Remada Baixa na Polia",3,20),
                    ("Desenvolvimento com Barra",3,20), ("Rosca Direta",3,20), ("Tríceps Pulley Barra Reta",3,20)),
                b.Dia("Lower", "Inferiores", 1,
                    ("Agachamento Livre",3,20), ("Leg Press 45°",3,20), ("Stiff",3,20), ("Cadeira Extensora",3,20),
                    ("Cadeira Flexora",3,20), ("Panturrilha em Pé",3,20)),
            }
        });

        // ===================== MASCULINO / INTERMEDIÁRIO / EMAGRECIMENTO =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABC Emagrecimento",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps + Cardio", 0,
                    ("Supino Reto",3,15), ("Supino Inclinado",3,15), ("Crossover",3,15),
                    ("Tríceps Pulley Barra Reta",3,15), ("Tríceps Pulley Corda",3,15), ("Crunch Máquina",3,20)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",3,15), ("Remada Baixa na Polia",3,15), ("Pulldown na Polia",3,15),
                    ("Rosca Direta",3,15), ("Rosca Martelo",3,15), ("Prancha Clássica",3,30)),
                b.Dia("C", "Pernas e Ombros", 2,
                    ("Agachamento Livre",3,15), ("Leg Press 45°",3,15), ("Stiff",3,15),
                    ("Desenvolvimento com Barra",3,15), ("Elevação Lateral",3,15), ("Panturrilha em Pé",3,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Circuito Avançado",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Circuito — 4 voltas", 0,
                    ("Agachamento Livre",4,15), ("Flexão de Braço",4,15), ("Remada Baixa na Polia",4,15),
                    ("Desenvolvimento com Barra",4,15), ("Burpee",4,10), ("Abdominal no Solo",4,20),
                    ("Corrida Estacionária",4,30)),
            }
        });

        // ===================== MASCULINO / AVANÇADO / HIPERTROFIA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDE",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito", 0,
                    ("Supino Reto",5,8), ("Supino com Halter Inclinado",4,10), ("Crucifixo Inclinado",4,11),
                    ("Crossover",4,11), ("Crucifixo Máquina (Peck Deck)",4,12)),
                b.Dia("B", "Costas", 1,
                    ("Barra Fixa Pronada",5,8), ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10),
                    ("Remada Cavalinho (T-Bar Row)",4,10), ("Pulldown na Polia",4,12)),
                b.Dia("C", "Pernas", 2,
                    ("Agachamento Livre",5,8), ("Leg Press 45°",4,11), ("Stiff",4,10), ("Cadeira Extensora",4,12),
                    ("Cadeira Flexora",4,12), ("Panturrilha em Pé",5,18)),
                b.Dia("D", "Ombros", 3,
                    ("Desenvolvimento com Barra",5,9), ("Elevação Lateral",4,12), ("Elevação Frontal",4,12),
                    ("Crucifixo Invertido",4,12), ("Encolhimento com Barra",4,14)),
                b.Dia("E", "Braços", 4,
                    ("Rosca Direta",4,10), ("Rosca Scott",4,10), ("Rosca Martelo",4,10), ("Tríceps Testa",4,10),
                    ("Tríceps Pulley Barra Reta",4,10), ("Tríceps Francês",4,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDEF",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito", 0,
                    ("Supino Reto",5,8), ("Supino com Halter Inclinado",4,10), ("Crucifixo Inclinado",4,12), ("Crossover",4,12)),
                b.Dia("B", "Costas", 1,
                    ("Barra Fixa Pronada",5,8), ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10),
                    ("Remada Cavalinho (T-Bar Row)",4,10)),
                b.Dia("C", "Quadríceps", 2,
                    ("Agachamento Livre",5,8), ("Leg Press 45°",4,10), ("Hack Machine",4,10), ("Cadeira Extensora",4,12)),
                b.Dia("D", "Posterior e Glúteos", 3,
                    ("Stiff",5,8), ("Cadeira Flexora",4,12), ("Terra Romeno",4,10), ("Glúteo Máquina",4,12)),
                b.Dia("E", "Ombros", 4,
                    ("Desenvolvimento com Barra",5,8), ("Elevação Lateral",4,12), ("Elevação Frontal",4,12),
                    ("Crucifixo Invertido",4,12)),
                b.Dia("F", "Braços e Abdômen", 5,
                    ("Rosca Direta",4,10), ("Rosca Scott",4,10), ("Rosca Martelo",4,10), ("Tríceps Testa",4,10),
                    ("Tríceps Pulley Barra Reta",4,10), ("Crunch Máquina",4,20), ("Prancha Clássica",4,45)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Push Pull Legs (PPL)",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Reto",5,8), ("Supino com Halter Inclinado",4,10), ("Desenvolvimento com Barra",4,10),
                    ("Elevação Lateral",4,12), ("Tríceps Testa",4,10), ("Tríceps Pulley Barra Reta",4,10)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Barra Fixa Pronada",5,8), ("Puxada Frontal Aberta",4,10), ("Remada Curvada com Barra",4,10),
                    ("Remada Baixa na Polia",4,10), ("Rosca Direta",4,10), ("Rosca Martelo",4,10)),
                b.Dia("Legs", "Pernas", 2,
                    ("Agachamento Livre",5,8), ("Leg Press 45°",4,10), ("Stiff",4,10), ("Cadeira Extensora",4,12),
                    ("Cadeira Flexora",4,12), ("Panturrilha em Pé",5,20)),
            }
        });

        // ===================== MASCULINO / AVANÇADO / FORÇA =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Força",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Reto",6,4), ("Supino com Halter Inclinado",5,5), ("Desenvolvimento com Barra",5,5),
                    ("Paralelas",4,6), ("Tríceps Testa",4,6)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Barra Fixa com Peso",6,4), ("Remada Curvada com Barra",5,5), ("Levantamento Terra",5,4),
                    ("Rosca Direta",4,6), ("Rosca Scott",4,6)),
                b.Dia("Legs", "Pernas", 2,
                    ("Agachamento Livre",6,4), ("Leg Press 45°",5,5), ("Terra Romeno",5,5), ("Panturrilha em Pé",5,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDE Força",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito", 0,
                    ("Supino Reto",6,4), ("Supino com Halter Inclinado",5,5), ("Paralelas",4,6)),
                b.Dia("B", "Costas", 1,
                    ("Barra Fixa Pronada",6,4), ("Remada Curvada com Barra",5,5), ("Levantamento Terra",5,4)),
                b.Dia("C", "Pernas", 2,
                    ("Agachamento Livre",6,4), ("Leg Press 45°",5,5), ("Terra Romeno",5,5)),
                b.Dia("D", "Ombros", 3,
                    ("Desenvolvimento com Barra",6,4), ("Elevação Lateral",4,8), ("Encolhimento com Barra",4,8)),
                b.Dia("E", "Braços", 4,
                    ("Rosca Direta",5,6), ("Rosca Scott",5,6), ("Tríceps Testa",5,6), ("Tríceps Pulley Barra Reta",5,6)),
            }
        });

        // ===================== MASCULINO / AVANÇADO / RESISTÊNCIA MUSCULAR =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Resistência",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Reto",4,20), ("Supino com Halter Inclinado",4,20), ("Desenvolvimento com Barra",4,20),
                    ("Elevação Lateral",4,20), ("Tríceps Pulley Barra Reta",4,20)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,20), ("Remada Curvada com Barra",4,20), ("Remada Baixa na Polia",4,20),
                    ("Rosca Direta",4,20), ("Rosca Martelo",4,20)),
                b.Dia("Legs", "Pernas", 2,
                    ("Agachamento Livre",4,20), ("Leg Press 45°",4,20), ("Stiff",4,20), ("Cadeira Flexora",4,20),
                    ("Panturrilha em Pé",4,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDE Resistência",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito", 0,
                    ("Supino Reto",4,20), ("Supino Inclinado",4,20), ("Crossover",4,20), ("Crucifixo Máquina (Peck Deck)",4,20)),
                b.Dia("B", "Costas", 1,
                    ("Puxada Frontal Aberta",4,20), ("Remada Curvada com Barra",4,20), ("Remada Baixa na Polia",4,20),
                    ("Pulldown na Polia",4,20)),
                b.Dia("C", "Pernas", 2,
                    ("Agachamento Livre",4,20), ("Leg Press 45°",4,20), ("Cadeira Extensora",4,20), ("Cadeira Flexora",4,20)),
                b.Dia("D", "Ombros", 3,
                    ("Desenvolvimento com Barra",4,20), ("Elevação Lateral",4,20), ("Crucifixo Invertido",4,20)),
                b.Dia("E", "Braços", 4,
                    ("Rosca Direta",4,20), ("Rosca Martelo",4,20), ("Tríceps Testa",4,20), ("Tríceps Pulley Barra Reta",4,20)),
            }
        });

        // ===================== MASCULINO / AVANÇADO / EMAGRECIMENTO =====================

        modelos.Add(new ModeloTreino
        {
            Nome = "PPL Emagrecimento",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("Push", "Peito, Ombro e Tríceps", 0,
                    ("Supino Reto",4,15), ("Supino com Halter Inclinado",4,15), ("Desenvolvimento com Barra",4,15),
                    ("Elevação Lateral",4,15), ("Tríceps Pulley Barra Reta",4,15)),
                b.Dia("Pull", "Costas e Bíceps", 1,
                    ("Puxada Frontal Aberta",4,15), ("Remada Curvada com Barra",4,15), ("Remada Baixa na Polia",4,15),
                    ("Rosca Direta",4,15), ("Rosca Martelo",4,15)),
                b.Dia("Legs", "Pernas + Cardio", 2,
                    ("Agachamento Livre",4,15), ("Leg Press 45°",4,15), ("Stiff",4,15), ("Cadeira Flexora",4,15),
                    ("Panturrilha em Pé",4,20)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "ABCDEF Emagrecimento",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito", 0,
                    ("Supino Reto",4,15), ("Supino Inclinado",4,15), ("Crossover",4,15)),
                b.Dia("B", "Costas", 1,
                    ("Puxada Frontal Aberta",4,15), ("Remada Curvada com Barra",4,15), ("Remada Baixa na Polia",4,15)),
                b.Dia("C", "Quadríceps", 2,
                    ("Agachamento Livre",4,15), ("Leg Press 45°",4,15), ("Cadeira Extensora",4,15)),
                b.Dia("D", "Posterior e Glúteos", 3,
                    ("Stiff",4,15), ("Cadeira Flexora",4,15), ("Glúteo Máquina",4,15)),
                b.Dia("E", "Ombros", 4,
                    ("Desenvolvimento com Barra",4,15), ("Elevação Lateral",4,15), ("Crucifixo Invertido",4,15)),
                b.Dia("F", "Braços e Abdômen + Cardio", 5,
                    ("Rosca Direta",4,15), ("Rosca Martelo",4,15), ("Tríceps Pulley Barra Reta",4,15),
                    ("Crunch Máquina",4,20), ("Prancha Clássica",4,45)),
            }
        });


        return modelos;
    }
}
