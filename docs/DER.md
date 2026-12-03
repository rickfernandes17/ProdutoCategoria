# DER - Produto / Categoria / Atributos Dinamicos

Modelo usado no projeto (SQLite + WinForms). Padrao **EAV** (Entity-Attribute-Value).

## Diagrama (texto)

```
Categoria (Id PK, Nome)
   | 1
   | define
   | N
Atributo (Id PK, CategoriaId FK, Nome, Tipo, Obrigatorio, Ordem)
   | 1
   | tem opcoes
   | N
AtributoOpcao (Id PK, AtributoId FK, Valor)

Categoria (Id PK, Nome)
   | 1
   | classifica
   | N
Produto (Id PK, Nome, CategoriaId FK)
   | 1
   | possui valores
   | N
ProdutoAtributo (Id PK, ProdutoId FK, AtributoId FK, Valor)
   | N
   | referencia
   | 1
Atributo (Id PK)
```

## Diagrama (Mermaid - renderiza no GitHub/VS Code com extensao)

```mermaid
erDiagram
    Categoria     ||--o{ Atributo        : "define"
    Categoria     ||--o{ Produto         : "classifica"
    Atributo      ||--o{ AtributoOpcao   : "tem opcoes"
    Produto       ||--o{ ProdutoAtributo : "possui valores"
    Atributo      ||--o{ ProdutoAtributo : "usado em"

    Categoria {
        INTEGER Id PK
        TEXT    Nome
    }
    Atributo {
        INTEGER Id PK
        INTEGER CategoriaId FK
        TEXT    Nome
        TEXT    Tipo
        INTEGER Obrigatorio
        INTEGER Ordem
    }
    AtributoOpcao {
        INTEGER Id PK
        INTEGER AtributoId FK
        TEXT    Valor
    }
    Produto {
        INTEGER Id PK
        TEXT    Nome
        INTEGER CategoriaId FK
    }
    ProdutoAtributo {
        INTEGER Id PK
        INTEGER ProdutoId FK
        INTEGER AtributoId FK
        TEXT    Valor
    }
```

## Cardinalidades

| Relacao | Regra |
|---|---|
| `Categoria` -> `Atributo` | 1:N - cada categoria tem varios atributos |
| `Categoria` -> `Produto` | 1:N - cada produto pertence a uma categoria |
| `Atributo` -> `AtributoOpcao` | 1:N - um atributo `lista` tem varias opcoes |
| `Produto` -> `ProdutoAtributo` | 1:N - um produto tem varios valores |
| `Atributo` -> `ProdutoAtributo` | 1:N - um atributo aparece em varios produtos |

## Por que EAV

- Adicionar uma categoria/atributo novo e apenas inserir linhas nas tabelas de configuracao.
- Nao precisa `ALTER TABLE` nem recompilar a tela: a interface gera os campos conforme o banco.
- O valor digitado fica em `ProdutoAtributo` ligado ao `Atributo` e ao `Produto`.

## Onde ver

- Versao visual: abra `docs/DER.html` no navegador.
- Versao texto: este arquivo `docs/DER.md`.
- Online: cole o bloco Mermaid em https://mermaid.live
