using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

public static class ModelosMasculinoSeedData
{
    public static List<ModeloTreino> Obter(ModeloTreinoBuilder b)
    {
        var modelos = new List<ModeloTreino>();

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

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 1x - Iniciante - Hipertrofia",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Chest Press Convergente",2,12), ("Puxada Triângulo",2,12), ("Agachamento Goblet",2,12), ("Leg Press Horizontal",2,12), ("Flexora Deitada",2,12), ("Elevação Pélvica na Máquina",2,12), ("Panturrilha no Hack",2,12), ("Pallof Press",2,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 2x - Iniciante - Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores e Core", 0,
                    ("Agachamento Goblet",3,6), ("Leg Press Horizontal",3,6), ("Flexora Deitada",3,6), ("Elevação Pélvica na Máquina",3,6), ("Panturrilha no Hack",3,6), ("Crunch na Polia Alta",3,6)),
                b.Dia("B", "Superiores", 1,
                    ("Chest Press Convergente",3,6), ("Puxada Triângulo",3,6), ("Desenvolvimento Landmine",3,6), ("Rosca Drag",3,6), ("Tríceps Barra V",3,6), ("Remada Máquina Pegada Pronada",3,6)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 3x - Iniciante - Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito, Ombros e Tríceps", 0,
                    ("Chest Press Convergente",3,15), ("Supino com Halteres Neutro",3,15), ("Desenvolvimento Landmine",3,15), ("Elevação Lateral com Halteres Sentado",3,15), ("Tríceps Barra V",3,15)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Triângulo",3,15), ("Remada Máquina Pegada Pronada",3,15), ("Pullover na Máquina",3,15), ("Rosca Drag",3,15), ("Rosca Martelo no Cabo",3,15)),
                b.Dia("C", "Pernas e Abdômen", 2,
                    ("Agachamento Goblet",3,15), ("Leg Press Horizontal",3,15), ("Flexora Deitada",3,15), ("Elevação Pélvica na Máquina",3,15), ("Panturrilha no Hack",3,15), ("Pallof Press",3,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 4x - Iniciante - Emagrecimento",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",2,15), ("Puxada Triângulo",2,15), ("Desenvolvimento Landmine",2,15), ("Rosca Drag",2,15), ("Tríceps Barra V",2,15)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",2,15), ("Leg Press Horizontal",2,15), ("Flexora Deitada",2,15), ("Elevação Pélvica na Máquina",2,15), ("Panturrilha no Hack",2,15)),
                b.Dia("C", "Upper B", 2,
                    ("Supino com Halteres Neutro",2,15), ("Remada Serrote com Halter",2,15), ("Desenvolvimento Arnold na Máquina",2,15), ("Rosca Scott com Halteres",2,15), ("Extensão de Tríceps no Cabo Cruzado",2,15)),
                b.Dia("D", "Lower B", 3,
                    ("Hack Squat Invertido",2,15), ("Passada Reversa",2,15), ("Nordic Curl",2,15), ("Hip Thrust Unilateral",2,15), ("Panturrilha Unilateral no Leg Press",2,15)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 5x - Iniciante - Hipertrofia",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Chest Press Convergente",2,12), ("Supino com Halteres Neutro",2,12), ("Crucifixo na Polia Alta",2,12), ("Tríceps Barra V",2,12), ("Tríceps Testa com Halteres",2,12)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Triângulo",2,12), ("Remada Máquina Pegada Pronada",2,12), ("Pullover na Máquina",2,12), ("Rosca Drag",2,12), ("Rosca Martelo no Cabo",2,12)),
                b.Dia("C", "Pernas A", 2,
                    ("Agachamento Goblet",2,12), ("Leg Press Horizontal",2,12), ("Flexora Deitada",2,12), ("Panturrilha no Hack",2,12)),
                b.Dia("D", "Ombros e Trapézio", 3,
                    ("Desenvolvimento Landmine",2,12), ("Elevação Lateral com Halteres Sentado",2,12), ("Crucifixo Invertido na Polia",2,12), ("Encolhimento no Smith",2,12), ("Farmer Walk",2,12)),
                b.Dia("E", "Pernas B e Core", 4,
                    ("Hack Squat Invertido",2,12), ("Passada Reversa",2,12), ("Nordic Curl",2,12), ("Elevação Pélvica na Máquina",2,12), ("Crunch na Polia Alta",2,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 6x - Iniciante - Hipertrofia",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Push A", 0,
                    ("Chest Press Convergente",2,12), ("Supino com Halteres Neutro",2,12), ("Desenvolvimento Landmine",2,12), ("Tríceps Barra V",2,12)),
                b.Dia("B", "Pull A", 1,
                    ("Puxada Triângulo",2,12), ("Remada Máquina Pegada Pronada",2,12), ("Rosca Drag",2,12), ("Rosca Martelo no Cabo",2,12)),
                b.Dia("C", "Legs A", 2,
                    ("Agachamento Goblet",2,12), ("Leg Press Horizontal",2,12), ("Flexora Deitada",2,12), ("Panturrilha no Hack",2,12)),
                b.Dia("D", "Push B", 3,
                    ("Crucifixo na Polia Alta",2,12), ("Desenvolvimento Arnold na Máquina",2,12), ("Elevação Lateral Inclinado",2,12), ("Extensão de Tríceps no Cabo Cruzado",2,12)),
                b.Dia("E", "Pull B", 4,
                    ("Puxada Alta na Máquina",2,12), ("Pullover na Máquina",2,12), ("Remada Serrote com Halter",2,12), ("Rosca Scott com Halteres",2,12)),
                b.Dia("F", "Legs B", 5,
                    ("Hack Squat Invertido",2,12), ("Passada Reversa",2,12), ("Nordic Curl",2,12), ("Hip Thrust Unilateral",2,12), ("Pallof Press",2,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 1x - Intermediario - Hipertrofia",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Chest Press Convergente",3,10), ("Puxada Triângulo",3,10), ("Agachamento Goblet",3,10), ("Leg Press Horizontal",3,10), ("Flexora Deitada",3,10), ("Elevação Pélvica na Máquina",3,10), ("Panturrilha no Hack",3,10), ("Pallof Press",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 2x - Intermediario - Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores e Core", 0,
                    ("Agachamento Goblet",4,5), ("Leg Press Horizontal",4,5), ("Flexora Deitada",4,5), ("Elevação Pélvica na Máquina",4,5), ("Panturrilha no Hack",4,5), ("Crunch na Polia Alta",4,5)),
                b.Dia("B", "Superiores", 1,
                    ("Chest Press Convergente",4,5), ("Puxada Triângulo",4,5), ("Desenvolvimento Landmine",4,5), ("Rosca Drag",4,5), ("Tríceps Barra V",4,5), ("Remada Máquina Pegada Pronada",4,5)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 3x - Intermediario - Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito, Ombros e Tríceps", 0,
                    ("Chest Press Convergente",4,14), ("Supino com Halteres Neutro",4,14), ("Desenvolvimento Landmine",4,14), ("Elevação Lateral com Halteres Sentado",4,14), ("Tríceps Barra V",4,14)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Triângulo",4,14), ("Remada Máquina Pegada Pronada",4,14), ("Pullover na Máquina",4,14), ("Rosca Drag",4,14), ("Rosca Martelo no Cabo",4,14)),
                b.Dia("C", "Pernas e Abdômen", 2,
                    ("Agachamento Goblet",4,14), ("Leg Press Horizontal",4,14), ("Flexora Deitada",4,14), ("Elevação Pélvica na Máquina",4,14), ("Panturrilha no Hack",4,14), ("Pallof Press",4,14)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 4x - Intermediario - Emagrecimento",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",3,14), ("Puxada Triângulo",3,14), ("Desenvolvimento Landmine",3,14), ("Rosca Drag",3,14), ("Tríceps Barra V",3,14)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",3,14), ("Leg Press Horizontal",3,14), ("Flexora Deitada",3,14), ("Elevação Pélvica na Máquina",3,14), ("Panturrilha no Hack",3,14)),
                b.Dia("C", "Upper B", 2,
                    ("Supino com Halteres Neutro",3,14), ("Remada Serrote com Halter",3,14), ("Desenvolvimento Arnold na Máquina",3,14), ("Rosca Scott com Halteres",3,14), ("Extensão de Tríceps no Cabo Cruzado",3,14)),
                b.Dia("D", "Lower B", 3,
                    ("Hack Squat Invertido",3,14), ("Passada Reversa",3,14), ("Nordic Curl",3,14), ("Hip Thrust Unilateral",3,14), ("Panturrilha Unilateral no Leg Press",3,14)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 5x - Intermediario - Hipertrofia",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Chest Press Convergente",3,10), ("Supino com Halteres Neutro",3,10), ("Crucifixo na Polia Alta",3,10), ("Tríceps Barra V",3,10), ("Tríceps Testa com Halteres",3,10)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Triângulo",3,10), ("Remada Máquina Pegada Pronada",3,10), ("Pullover na Máquina",3,10), ("Rosca Drag",3,10), ("Rosca Martelo no Cabo",3,10)),
                b.Dia("C", "Pernas A", 2,
                    ("Agachamento Goblet",3,10), ("Leg Press Horizontal",3,10), ("Flexora Deitada",3,10), ("Panturrilha no Hack",3,10)),
                b.Dia("D", "Ombros e Trapézio", 3,
                    ("Desenvolvimento Landmine",3,10), ("Elevação Lateral com Halteres Sentado",3,10), ("Crucifixo Invertido na Polia",3,10), ("Encolhimento no Smith",3,10), ("Farmer Walk",3,10)),
                b.Dia("E", "Pernas B e Core", 4,
                    ("Hack Squat Invertido",3,10), ("Passada Reversa",3,10), ("Nordic Curl",3,10), ("Elevação Pélvica na Máquina",3,10), ("Crunch na Polia Alta",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 6x - Intermediario - Hipertrofia",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Intermediario,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Push A", 0,
                    ("Chest Press Convergente",3,10), ("Supino com Halteres Neutro",3,10), ("Desenvolvimento Landmine",3,10), ("Tríceps Barra V",3,10)),
                b.Dia("B", "Pull A", 1,
                    ("Puxada Triângulo",3,10), ("Remada Máquina Pegada Pronada",3,10), ("Rosca Drag",3,10), ("Rosca Martelo no Cabo",3,10)),
                b.Dia("C", "Legs A", 2,
                    ("Agachamento Goblet",3,10), ("Leg Press Horizontal",3,10), ("Flexora Deitada",3,10), ("Panturrilha no Hack",3,10)),
                b.Dia("D", "Push B", 3,
                    ("Crucifixo na Polia Alta",3,10), ("Desenvolvimento Arnold na Máquina",3,10), ("Elevação Lateral Inclinado",3,10), ("Extensão de Tríceps no Cabo Cruzado",3,10)),
                b.Dia("E", "Pull B", 4,
                    ("Puxada Alta na Máquina",3,10), ("Pullover na Máquina",3,10), ("Remada Serrote com Halter",3,10), ("Rosca Scott com Halteres",3,10)),
                b.Dia("F", "Legs B", 5,
                    ("Hack Squat Invertido",3,10), ("Passada Reversa",3,10), ("Nordic Curl",3,10), ("Hip Thrust Unilateral",3,10), ("Pallof Press",3,10)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 1x - Avancado - Hipertrofia",
            FrequenciaSemanal = 1,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Corpo Todo", 0,
                    ("Chest Press Convergente",4,8), ("Puxada Triângulo",4,8), ("Agachamento Goblet",4,8), ("Leg Press Horizontal",4,8), ("Flexora Deitada",4,8), ("Elevação Pélvica na Máquina",4,8), ("Panturrilha no Hack",4,8), ("Pallof Press",4,8)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 2x - Avancado - Força",
            FrequenciaSemanal = 2,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Forca,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Inferiores e Core", 0,
                    ("Agachamento Goblet",5,4), ("Leg Press Horizontal",5,4), ("Flexora Deitada",5,4), ("Elevação Pélvica na Máquina",5,4), ("Panturrilha no Hack",5,4), ("Crunch na Polia Alta",5,4)),
                b.Dia("B", "Superiores", 1,
                    ("Chest Press Convergente",5,4), ("Puxada Triângulo",5,4), ("Desenvolvimento Landmine",5,4), ("Rosca Drag",5,4), ("Tríceps Barra V",5,4), ("Remada Máquina Pegada Pronada",5,4)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 3x - Avancado - Resistência Muscular",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.ResistenciaMuscular,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito, Ombros e Tríceps", 0,
                    ("Chest Press Convergente",5,12), ("Supino com Halteres Neutro",5,12), ("Desenvolvimento Landmine",5,12), ("Elevação Lateral com Halteres Sentado",5,12), ("Tríceps Barra V",5,12)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Triângulo",5,12), ("Remada Máquina Pegada Pronada",5,12), ("Pullover na Máquina",5,12), ("Rosca Drag",5,12), ("Rosca Martelo no Cabo",5,12)),
                b.Dia("C", "Pernas e Abdômen", 2,
                    ("Agachamento Goblet",5,12), ("Leg Press Horizontal",5,12), ("Flexora Deitada",5,12), ("Elevação Pélvica na Máquina",5,12), ("Panturrilha no Hack",5,12), ("Pallof Press",5,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 4x - Avancado - Emagrecimento",
            FrequenciaSemanal = 4,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Emagrecimento,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Upper A", 0,
                    ("Chest Press Convergente",4,12), ("Puxada Triângulo",4,12), ("Desenvolvimento Landmine",4,12), ("Rosca Drag",4,12), ("Tríceps Barra V",4,12)),
                b.Dia("B", "Lower A", 1,
                    ("Agachamento Goblet",4,12), ("Leg Press Horizontal",4,12), ("Flexora Deitada",4,12), ("Elevação Pélvica na Máquina",4,12), ("Panturrilha no Hack",4,12)),
                b.Dia("C", "Upper B", 2,
                    ("Supino com Halteres Neutro",4,12), ("Remada Serrote com Halter",4,12), ("Desenvolvimento Arnold na Máquina",4,12), ("Rosca Scott com Halteres",4,12), ("Extensão de Tríceps no Cabo Cruzado",4,12)),
                b.Dia("D", "Lower B", 3,
                    ("Hack Squat Invertido",4,12), ("Passada Reversa",4,12), ("Nordic Curl",4,12), ("Hip Thrust Unilateral",4,12), ("Panturrilha Unilateral no Leg Press",4,12)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 5x - Avancado - Hipertrofia",
            FrequenciaSemanal = 5,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Peito e Tríceps", 0,
                    ("Chest Press Convergente",4,8), ("Supino com Halteres Neutro",4,8), ("Crucifixo na Polia Alta",4,8), ("Tríceps Barra V",4,8), ("Tríceps Testa com Halteres",4,8)),
                b.Dia("B", "Costas e Bíceps", 1,
                    ("Puxada Triângulo",4,8), ("Remada Máquina Pegada Pronada",4,8), ("Pullover na Máquina",4,8), ("Rosca Drag",4,8), ("Rosca Martelo no Cabo",4,8)),
                b.Dia("C", "Pernas A", 2,
                    ("Agachamento Goblet",4,8), ("Leg Press Horizontal",4,8), ("Flexora Deitada",4,8), ("Panturrilha no Hack",4,8)),
                b.Dia("D", "Ombros e Trapézio", 3,
                    ("Desenvolvimento Landmine",4,8), ("Elevação Lateral com Halteres Sentado",4,8), ("Crucifixo Invertido na Polia",4,8), ("Encolhimento no Smith",4,8), ("Farmer Walk",4,8)),
                b.Dia("E", "Pernas B e Core", 4,
                    ("Hack Squat Invertido",4,8), ("Passada Reversa",4,8), ("Nordic Curl",4,8), ("Elevação Pélvica na Máquina",4,8), ("Crunch na Polia Alta",4,8)),
            }
        });

        modelos.Add(new ModeloTreino
        {
            Nome = "Masculino 6x - Avancado - Hipertrofia",
            FrequenciaSemanal = 6,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Avancado,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                b.Dia("A", "Push A", 0,
                    ("Chest Press Convergente",4,8), ("Supino com Halteres Neutro",4,8), ("Desenvolvimento Landmine",4,8), ("Tríceps Barra V",4,8)),
                b.Dia("B", "Pull A", 1,
                    ("Puxada Triângulo",4,8), ("Remada Máquina Pegada Pronada",4,8), ("Rosca Drag",4,8), ("Rosca Martelo no Cabo",4,8)),
                b.Dia("C", "Legs A", 2,
                    ("Agachamento Goblet",4,8), ("Leg Press Horizontal",4,8), ("Flexora Deitada",4,8), ("Panturrilha no Hack",4,8)),
                b.Dia("D", "Push B", 3,
                    ("Crucifixo na Polia Alta",4,8), ("Desenvolvimento Arnold na Máquina",4,8), ("Elevação Lateral Inclinado",4,8), ("Extensão de Tríceps no Cabo Cruzado",4,8)),
                b.Dia("E", "Pull B", 4,
                    ("Puxada Alta na Máquina",4,8), ("Pullover na Máquina",4,8), ("Remada Serrote com Halter",4,8), ("Rosca Scott com Halteres",4,8)),
                b.Dia("F", "Legs B", 5,
                    ("Hack Squat Invertido",4,8), ("Passada Reversa",4,8), ("Nordic Curl",4,8), ("Hip Thrust Unilateral",4,8), ("Pallof Press",4,8)),
            }
        });


        return modelos;
    }
}
