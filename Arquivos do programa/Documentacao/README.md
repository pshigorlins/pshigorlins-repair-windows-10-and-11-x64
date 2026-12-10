# PSHIGORLINS | Ferramenta de Reparo Geral do Windows 6.1

Revisão baseada na distribuição 6.0. Requer validação da nova compilação e dos recursos acrescentados em Windows antes de publicação pública.

- Windows 10/11 x64; .NET Framework 4.8+; C# 5; Windows Forms.
- 49 opções em 10 categorias, 41 imagens PNG e 13 sons WAV.
- Abra `CLIQUE AQUI PARA INICIAR.bat`. No primeiro acesso, o BAT compila localmente o C# e cria `Arquivos do programa/PSHIGORLINS_6.1.exe`. Não exige instalar C# separadamente. O código está em `Arquivos do programa/Codigo-fonte`.
- Atualização de aplicativos: consulte as atualizações disponíveis e/ou execute `winget upgrade --all --source winget` com confirmação. O programa resolve o pacote App Installer registrado para o usuário, em WindowsApps na pasta Program Files; não usa executáveis encontrados por PATH. Não força pacotes fixados, não ignora verificações do WinGet e não solicita reinicialização automática. Requer WinGet compatível, registrado e acessível; outros locais de instalação podem não ser aceitos. Não cobre todos os aplicativos e nem a Microsoft Store inteira.
- Drivers e hardware: identificação WMI, inventário de drivers, acesso ao Windows Update e sites dos fabricantes reconhecidos; escolha o modelo e sistema corretos. Sem instalação automática de drivers ou BIOS.
- Continuam manuais: ponto de restauração, Windows Update, Visual C++ e DirectX. Alguns diagnósticos externos também exigem ação do usuário. Nenhuma mudança de política PowerShell, nenhum desvio de proteção.
- A parada é segura após a tarefa corrente; o WinGet em lote pode demorar e abrir instaladores. Consulte o registro para resultados por programa; a saída do WinGet aparece ao terminar o processo.
- Sem assinatura digital; detecções devem ser avaliadas pelos fabricantes. O VirusTotal de outra versão não valida o novo binário.

## Validação

`Compilar.bat` mantém `compilacao.log` e não substitui o EXE por compilação incompleta. Extraia sempre em uma pasta nova. O arquivo `validar-windows.yml` pode ser copiado para `.github/workflows/` na raiz do GitHub. Execute Actions manualmente para compilar e conferir metadados sem executar reparos. Esta execução ainda não ocorreu. Veja TESTES.md e REVISAO.md.

Código disponibilizado para consulta; nenhuma licença adicional foi concedida por esta revisão.
