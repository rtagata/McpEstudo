using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpEstudo.Prompts;

[McpServerPromptType]
public sealed class EstudoPrompts
{
    [McpServerPrompt(Name = "explicar-codigo")]
    [Description("Explica um trecho de código passo a passo, em português simples.")]
    public string ExplicarCodigo(
        [Description("Trecho de código que deve ser explicado")] string codigo)
    {
        return $"Explique o código abaixo passo a passo, em português simples, como se eu estivesse aprendendo. Mostre o que cada parte faz e por quê.\n\n```csharp\n{codigo}\n```";
    }

    [McpServerPrompt(Name = "revisar-codigo")]
    [Description("Revisa um trecho de código procurando bugs, com nível de gravidade.")]
    public string RevisarCodigo(
        [Description("Trecho de código que deve ser revisado")] string codigo)
    {
        return $"Revise o código abaixo procurando bugs: referência nula, exceção não tratada, divisão por zero, vazamento de recurso, problema de performance e de segurança. Para cada problema encontrado, mostre a linha, explique o risco e sugira a correção. Classifique cada um como alto, médio ou baixo. Se não encontrar nada, diga que não encontrou.\n\n```csharp\n{codigo}\n```";
    }
}