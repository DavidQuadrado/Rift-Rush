# Barra de HUD – Rift Rush (Dimensão 1)

Pixel art feita para a resolução base de 320×180. Tamanho nativo da barra montada: 168×30 px.

## Importação (todas as imagens)
- Texture Type: Sprite (2D and UI)
- Pixels Per Unit: 16
- Filter Mode: Point (no filter)
- Compression: None
- Ficheiros com "frames": Sprite Mode = Multiple, Slice > Grid By Cell Size (largura indicada no nome)

## Peças
| Pasta | Ficheiro | Uso |
| --- | --- | --- |
| Painel | painel_9slice_48x24 | Fundo da barra. Sprite Editor > Border = 8 px em todos os lados; Image Type = Sliced |
| Painel | separador_3x18 | Linha entre grupos |
| Slots | slot_habilidade_ativo / normal / bloqueado (22×22) | Moldura de cada habilidade |
| Habilidades | icone_duplo_salto, icone_dash (16×16 e versão com brilho 24×24) | Ícone dentro do slot quando desbloqueada |
| Habilidades | icone_bloqueado (16×16) | Cadeado para habilidade ainda não obtida |
| Bateria | bateria_hud_10x16 (+ 4 frames animados) | Ícone do contador de baterias |
| Numeros | num_0…9, num_x (6×9) e fonte em tira | Contador "x 1" |
| Vidas | vida_cheia, vida_vazia (12×12), vida_perder (4 frames), versão com brilho | Vidas restantes |

## Montagem no Canvas (referência a 1×; multiplicar pela escala do Canvas)
- Painel: 168×30, canto superior esquerdo a (6, 6)
- Slot 1 em x=5, Slot 2 em x=30 (y=4); ícone centrado a +3 px
- Separador em x=55; bateria em x=63; "x" em x=77; número em x=84
- Separador em x=95; vidas em x=104, 120, 136 (y=9), espaçadas 16 px

## Lógica sugerida
- Ao desbloquear uma habilidade: trocar o slot "bloqueado" por "ativo" e o cadeado pelo ícone.
- Ao perder uma vida: tocar a animação vida_perder e deixar vida_vazia.
- O número da bateria é desenhado com os sprites de dígitos (ou com uma fonte bitmap em TextMeshPro feita a partir da tira).

Canvas Scaler: Scale With Screen Size, referência 320×180, Match = 0.5, com Pixel Perfect ativo.
