# Revisão 6.1

Base: pacote 6.0_Distribuicao. Foram mantidos os corpos de execução das 41 opções originais, exceto a opção 13, reimplementada com WinGet. A consulta WinGet (49) e seis opções de drivers (43–48) foram adicionadas. As funções manuais continuam identificadas. A grade mede o texto, ajusta linhas e usa largura inteira explicitamente para diagnóstico de hardware e limpeza de temporários. A janela inicial passou a 1340 × 790, com atalhos mais largos e botões maiores; redes preservadas em uma coluna menor.

## Verificações feitas

- Mapeamento completo de 49 identificadores, 10 categorias e 49 destinos de execução; sem duplicações.
- Comparação textual dos corpos das tarefas 1–42: apenas o caso 13 foi alterado.
- Análise léxica de delimitadores C#, conferência de `await` nos blocos catch/finally, revisão manual das novas APIs. Isso não equivale a compilação.
- Verificação de 41 PNG, 13 WAV, ícone, manifesto, referências e recursos do compilador.
- ZIP e hashes conferidos. Nome versionado do EXE evita abrir acidentalmente o executável 6.0.

## Pendências

Não há compilador C#/.NET Framework ou Windows disponível neste ambiente. Compilação efetiva, layout em DPI real, execução do WinGet, detecção WMI e abertura dos links precisam ser testados. WinGet exige App Installer registrado em WindowsApps; se não localizado, o programa orienta a instalação oficial. Não se garante compatibilidade de todos os instaladores. O programa não instala BIOS nem drivers automaticamente.

Referências: Microsoft Learn WinGet upgrade; Microsoft Support atualizações opcionais de drivers; Microsoft Learn GetPackagesByPackageFamily; páginas oficiais NVIDIA, AMD, Intel e fabricantes.
