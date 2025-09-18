import math
nota = int(input("Escribe tu nota: "))

if nota < 0 or nota > 20:
    print("La nota debe estar entre 0 a 20")
else: 
    if 0 <= nota <= 10:
        calificacion = "Desaprobado"
    elif 11 <= nota <= 13:
        calificacion = "Regular"
    elif 14 <= nota <= 17:
        calificacion = "Bueno"
    elif 18 <= nota <= 20:
        calificacion = "Excelente"
    else:
        calificacion = "Nota fuera de rango"

    print("Tu nota es:", nota, calificacion)

    if nota >= 14 and nota % 2 == 0:
        print("Buen desempeño con nota par")

    if nota % 2 != 0 or nota < 11:
        print("Necesita reforzar")

    raiz = math.sqrt(nota)
    cubo = pow(nota, 3)

    print(f"Raíz cuadrada de la nota: {raiz:.1f}")
    print(f"Potencia al cubo de la nota: {cubo}")
