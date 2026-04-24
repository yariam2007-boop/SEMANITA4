peso = float(input("Ingrese su peso (kg): "))
estatura = float(input("Ingrese su estatura (m): "))

imc = peso / (estatura ** 2)

if imc < 18.5:
    clasificacion = "Bajo peso"
elif imc < 25:
    clasificacion = "Normal"
elif imc < 30:
    clasificacion = "Sobrepeso"
else:
    clasificacion = "Obesidad"

print("IMC:", round(imc, 2))
print("Clasificación:", clasificacion)