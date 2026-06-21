# Instrucciones para Ejecutar la App en Android Emulator

## ✅ Lo que se ha corregido:

1. **Ícono de la app** ✓ - Se actualizó al ícono correcto (user with shield)
2. **Imagen de fondo** ✓ - Cambiado a fondo beige (#F5F1E8) en ambas páginas
3. **Imagen del formulario** ✓ - Se agregó la imagen del formulario en la primera página
4. **Segunda página** ✓ - Ahora muestra claramente los datos del usuario (Username y Password)
5. **Navegación** ✓ - Arreglada la navegación entre páginas
6. **Credenciales** ✓ - Usuario: `peludo` | Contraseña: `123`

---

## 📱 Pasos para ejecutar en Android Emulator:

### 1. **Encender el Emulador:**
   - Abre **Android Studio**
   - Ve a **Device Manager** (lado derecho inferior)
   - Selecciona tu emulador (ej: "Pixel 4")
   - Haz clic en el botón **Play (▶️)**
   - Espera a que cargue completamente (puede tardar 1-2 minutos)
   - Verás el lock screen del emulador

### 2. **Ejecutar desde Visual Studio:**
   - En Visual Studio, arriba a la derecha verás un dropdown
   - Cambia de "Windows Machine" a tu emulador Android (ej: "Android Emulator Pixel 4")
   - Haz clic en el botón **Play (▶️)** verde
   - Visual Studio compilará y desplegará la app

### 3. **O ejecutar desde Terminal:**
   ```powershell
   cd C:\Users\andre\source\repos\multiformulario\multiformulario
   dotnet build -f net10.0-android -c Debug
   dotnet run -f net10.0-android
   ```

### 4. **Probar la App:**
   - **Primera pantalla:** 
     - Username: `peludo`
     - Password: `123`
     - Haz clic en **Login**
   - **Segunda pantalla:**
     - Verás tus credenciales mostradas
     - Haz clic en **Return to Login** para volver

---

## 🐛 Si tienes problemas:

- Si el emulador no aparece en Visual Studio, reinicia Visual Studio
- Si la compilación falla, limpia: `dotnet clean`
- Si sigue sin funcionar, verifica que ANDROID_SDK_ROOT esté configurado

---

## 📂 Archivos clave:
- `MainPage.xaml` - Formulario de login
- `SecondPage.xaml` - Página de bienvenida
- `Models/CredentialsData.cs` - Clase para transferir datos
- `Resources/Images/` - Carpeta con imágenes
