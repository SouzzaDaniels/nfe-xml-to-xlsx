# FormsProdut

Aplicação desktop desenvolvida em C# para automatizar o cadastro de produtos em sistemas de emissão de NFC-e.

## Problema

Pequenos comércios recebem mercadorias com dezenas ou centenas de produtos novos.

O sistema utilizado pela empresa aceita apenas importação via XLSX e CSV, não permitindo importar diretamente o XML da NF-e.

Isso obriga o usuário a cadastrar produtos manualmente.

## Solução

O FormsProdut converte arquivos XML de NF-e em planilhas compatíveis com o sistema de gestão, automatizando o processo de cadastro em massa.

## Funcionalidades atuais

- Leitura de XML da NF-e
- Extração dos produtos
- Mapeamento das informações principais
- Geração de planilhas para importação

## Tecnologias utilizadas

- C#
- Windows Forms
- .NET Framework
- XML LINQ
- ClosedXML

## Arquitetura

```text
FormsProdut
│
├── Models
│   ├── ProductModel.cs
│   └── ProductView.cs
│
├── Form1.cs
├── Program.cs
└── packages.config