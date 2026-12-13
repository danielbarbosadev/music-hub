# MusicHub

O MusicHub é uma aplicação web para descobrir músicas, álbuns e artistas, salvar favoritos e montar playlists. O ouvinte organiza sua coleção e acessa as faixas por links do Spotify. A equipe de administração mantém o catálogo e gerencia as contas.

**[Como executar](#como-executar) · [Estrutura do projeto](#estrutura-do-projeto) · [Como testar](#como-testar)**

## O que dá para fazer

| Área | Funcionalidades |
| --- | --- |
| Acesso | Criar uma conta de ouvinte em duas etapas, entrar com e-mail e senha e encerrar a sessão. |
| Home | Descobrir músicas, álbuns e artistas em ordem aleatória e expandir as listas com **Ver mais**. |
| Explorar | Buscar músicas, álbuns, artistas e ouvintes ativos pelo nome. A pesquisa ignora acentos e maiúsculas e exibe até 20 resultados por página. |
| Catálogo | Abrir a página de um artista, consultar as faixas de um álbum, acessar links do Spotify e favoritar músicas e álbuns. |
| Perfil | Editar informações e foto, visitar outros perfis e consultar playlists. |
| Playlists | Criar listas com nome, descrição e capa, adicionar músicas, consultar as faixas e excluir playlists próprias. |
| Administração | Cadastrar e excluir artistas, álbuns e músicas, cadastrar administradores e desativar ou reativar contas. |

## Como executar

O projeto usa **ASP.NET Core MVC com .NET 10**, Razor, Entity Framework Core 10 e SQL Server. A interface usa HTML, CSS e JavaScript. O passo a passo abaixo usa Windows, PowerShell e autenticação do Windows no SQL Server.

### 1. Preparar o ambiente

Instale o [Git](https://git-scm.com/downloads), o [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0), uma instância do [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) e o [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/ssms/install/install). O SQL Server Express LocalDB também serve para desenvolvimento local.

```powershell
git clone https://github.com/danielbarbosadev/music-hub.git
cd music-hub
dotnet restore
```

Para testar a versão de integração antes do merge, execute `git switch integracao` na pasta do projeto.

### 2. Configurar o ambiente local

Na raiz do projeto, ao lado de `music-hub.csproj`, crie o arquivo de configuração local.

```powershell
Copy-Item .env.example .env
```

Preencha o arquivo `.env` com as configurações fornecidas pela equipe. Mantenha as credenciais apenas no ambiente local.

### 3. Iniciar a aplicação

Na pasta que contém o arquivo `music-hub.csproj`, execute:

```powershell
dotnet build
dotnet run --launch-profile http
```

Abra [localhost:5126](http://localhost:5126) e crie uma conta de ouvinte. Para usar HTTPS, execute `dotnet run --launch-profile https` e acesse [localhost:7080](https://localhost:7080). Os endereços estão em [launchSettings.json](Properties/launchSettings.json).

### 4. Acessar o painel administrativo

O cadastro público cria uma conta de ouvinte. Para acessar o painel, solicite uma conta administrativa à equipe.

## Estrutura do projeto

Principais pastas e arquivos do MusicHub.

```text
music-hub/
├── Controllers/
│   ├── AdminController.cs
│   ├── AlbumController.cs
│   ├── ArtistaController.cs
│   ├── CadastroController.cs
│   ├── ExplorarController.cs
│   ├── FotoUpload.cs
│   ├── HomeController.cs
│   ├── LoginController.cs
│   ├── MusicaController.cs
│   ├── PerfilController.cs
│   └── PlaylistsController.cs
├── Data/
├── Models/
├── Properties/
│   └── launchSettings.json
├── ViewModels/
├── Views/
│   ├── Admin/
│   ├── Album/
│   ├── Artista/
│   ├── Cadastro/
│   ├── Explorar/
│   │   └── Index.cshtml
│   ├── Home/
│   ├── Login/
│   ├── Musica/
│   ├── Perfil/
│   ├── Playlists/
│   └── Shared/
│       ├── _CampoFotoCadastro.cshtml
│       ├── _Footer.cshtml
│       ├── _Header.cshtml
│       ├── _Layout.cshtml
│       ├── _LayoutAdministrador.cshtml
│       └── _MenuLateral.cshtml
├── wwwroot/
│   ├── css/
│   ├── imgs/
│   └── js/
├── .env.example
├── .gitignore
├── appsettings.Development.json
├── appsettings.json
├── music-hub.csproj
├── Program.cs
└── README.md
```

| Caminho | Responsabilidade |
| --- | --- |
| [Program.cs](Program.cs) | Configuração do banco, autenticação por cookies, autorização e rotas. |
| [Controllers](Controllers) | Recebimento das requisições, validações e operações sobre o catálogo e as contas. |
| [ViewModels](ViewModels) | Dados de entrada dos formulários e informações preparadas para cada tela. |
| [Views](Views) | Páginas Razor, layouts e componentes compartilhados. |
| [Data](Data) e [Models](Models) | Contexto do EF Core, entidades e relacionamentos. |
| [wwwroot](wwwroot) | CSS, JavaScript, fontes, imagens e arquivos enviados pelos formulários. |

**Exemplo de fluxo.** Ao abrir **Explorar**, o [controller](Controllers/ExplorarController.cs) consulta o banco e preenche o [view model](ViewModels/ExplorarViewModel.cs). A [view](Views/Explorar/Index.cshtml) renderiza os cartões. O [JavaScript](wwwroot/js/explorar.js) filtra e pagina os resultados no navegador enquanto a pessoa digita.

## Como testar

- [ ] Cadastre um ouvinte, entre no sistema e confirme que a Home exibe o catálogo.
- [ ] Em **Explorar**, pesquise um artista, abra um álbum e confira as músicas. Limpe a busca e navegue entre as páginas.
- [ ] Favorite uma música e um álbum. Reabra os detalhes para conferir se a escolha foi salva.
- [ ] Crie uma playlist com capa, adicione uma música e confira a faixa no perfil. Teste também uma playlist sem capa.
- [ ] Entre com outro ouvinte e confira se cada conta vê suas próprias listas em **Minhas playlists**.
- [ ] Com uma conta administrativa, cadastre um artista, um álbum e uma música, nessa ordem. Confira os três na busca.
- [ ] Desative uma conta de teste, confira o bloqueio do acesso e reative a conta.

## Colaboração

O grupo usa a branch `integracao` para reunir e testar as mudanças antes do pull request para `main`.

[Repositório](https://github.com/danielbarbosadev/music-hub) · [Contribuidores](https://github.com/danielbarbosadev/music-hub/graphs/contributors)
