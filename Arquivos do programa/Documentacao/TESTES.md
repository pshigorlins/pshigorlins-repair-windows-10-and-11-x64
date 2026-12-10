# Testes 6.1 antes de publicação

1. Extraia o ZIP em uma pasta nova. Abra o BAT. Verifique que `PSHIGORLINS_6.1.exe` é criado e que `compilacao.log` não mostra erros. Repita em Windows 10 e 11 x64 com .NET Framework 4.8+.
2. Em Full HD, escala 100% e 125%, confira as 10 categorias e os 49 itens. Verifique textos completos, sobretudo Diagnóstico de hardware e dispositivos e Limpeza conservadora de temporários. Confira atalhos, redes, seleção independente, som, barra de progresso e unidade de disco. Redimensione a janela.
3. Drivers e hardware: inventário, GPU única e dupla, CPU Intel/AMD, placa-mãe/notebook e drivers instalados. Confira se o modelo é correto e se os links abrem somente quando escolhidos. Teste Windows Update sem instalar drivers inicialmente.
4. Atualizações: consulte antes de instalar. Em máquina de testes, selecione Atualizar aplicativos automaticamente e confira o resultado de cada programa. Teste ausência do WinGet, falta de internet e nenhum aplicativo elegível. Confira que nenhum comando de atualização é disparado ao abrir a ferramenta.
5. Verifique parada após tarefa, log e confirmação de reparos. Teste as demais opções em VM com snapshot/backup; não use reparos potencialmente invasivos em máquina de produção para validar.
6. Examine o EXE gerado e seu SHA-256, consulte o VirusTotal e encaminhe eventuais detecções aos fabricantes. Não ignore alertas. Publique apenas após validação.
