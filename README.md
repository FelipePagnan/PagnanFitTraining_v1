# 🏋️ Pagnan Fit Training

Aplicativo mobile desenvolvido com **.NET MAUI** para auxiliar praticantes de musculação no gerenciamento de treinos, acompanhamento da evolução e execução de fichas de treinamento.

O projeto foi desenvolvido utilizando uma arquitetura em camadas, promovendo a separação de responsabilidades entre interface, regras de negócio e persistência de dados. A aplicação segue o padrão **MVVM**, utiliza **Entity Framework Core** para acesso aos dados e **SQLite** para armazenamento local das informações.

---

## 📱 Funcionalidades

### Treinos

- Criação de fichas de treino personalizadas
- Edição e exclusão de treinos
- Organização dos exercícios por sessão
- Gerenciamento completo dos treinos

### Exercícios

- Cadastro de exercícios
- Associação de exercícios aos treinos
- Organização por grupos musculares
- Biblioteca de exercícios

### Execução de Treinos

- Registro das séries realizadas
- Controle das cargas utilizadas
- Cronômetro de descanso
- Registro das sessões de treino
- Histórico de execuções

### Evolução

- Acompanhamento da progressão dos exercícios
- Histórico de desempenho
- Consulta das cargas utilizadas ao longo do tempo

### Relatórios

- Exportação das informações dos treinos
- Geração de documentos em PDF

---

## 🏗️ Arquitetura

O projeto está organizado em três camadas principais:

```text
PagnanFitTraining
│
├── PagnanFitTraining.Maui
│   ├── Views
│   ├── ViewModels
│   ├── Services
│   ├── Resources
│   └── Configuração da aplicação
│
├── PagnanFitTraining.Core
│   ├── Models
│   ├── Interfaces
│   ├── Services
│   └── Utilitários
│
└── PagnanFitTraining.Data
    ├── Context
    ├── Repositories
    ├── Seed
    └── Migrations
```

### Responsabilidades

#### Core

Responsável pelas regras de negócio da aplicação.

- Modelos de domínio
- Interfaces
- Serviços
- Utilitários

#### Data

Responsável pela persistência dos dados.

- Entity Framework Core
- SQLite
- Repositórios
- Seed inicial da aplicação

#### Maui

Camada responsável pela interface do usuário.

- Views
- ViewModels
- Navegação
- Componentes visuais
- Serviços da aplicação

---

## 🛠️ Tecnologias Utilizadas

- .NET MAUI
- C#
- XAML
- Entity Framework Core
- SQLite
- MVVM
- Dependency Injection

---

## 📂 Principais Recursos

### Exercícios

Gerenciamento completo dos exercícios utilizados nas fichas de treinamento.

### Treinos

Criação, edição e organização de treinos personalizados.

### Histórico

Registro das sessões realizadas para acompanhamento da evolução do usuário.

### Progressão

Visualização do desempenho e evolução das cargas durante os treinos.

### Cronômetro

Controle dos intervalos de descanso durante a execução dos exercícios.

### Exportação

Geração de documentos em PDF contendo informações dos treinos.

---

## 🚀 Como Executar

### Pré-requisitos

- Visual Studio 2022 ou superior
- Workload .NET MAUI instalada
- .NET SDK compatível com o projeto

### Clonar o Projeto

```bash
git clone https://github.com/SEU-USUARIO/PagnanFitTraining.git
```

### Restaurar Dependências

```bash
dotnet restore
```

### Executar

```bash
dotnet build
```

Ou abra a solução no Visual Studio e execute a aplicação em:

- Android
- Windows
- iOS
- MacCatalyst

---

## 🗄️ Persistência

A aplicação utiliza **SQLite** como banco de dados local, integrado ao **Entity Framework Core**.

Durante a inicialização, a aplicação realiza o carregamento dos dados iniciais (Seed), disponibilizando exercícios e demais informações necessárias para utilização do sistema.

---

## 📈 Roadmap

- [ ] Sincronização em nuvem
- [ ] Compartilhamento de treinos
- [ ] Dashboard de evolução
- [ ] Backup automático
- [ ] Integração com dispositivos wearables
- [ ] Novos relatórios

---

## 👨‍💻 Autor

**Felipe Pagnan**

Software Engineer especializado em desenvolvimento .NET, arquitetura de software e aplicações multiplataforma.

LinkedIn:

https://www.linkedin.com/in/felipe-pagnan/

---

## 📄 Licença

Este projeto está sob a licença Pagnan.

Sinta-se à vontade para estudar, utilizar e contribuir com melhorias.