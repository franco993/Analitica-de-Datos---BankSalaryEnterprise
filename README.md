# Bank Marketing & Salary Enterprise Platform

Plataforma empresarial de ingeniería de datos, analítica avanzada, procesamiento distribuido, Machine Learning y servicios backend construida en **.NET Core 9**, **SQL Server / Azure SQL**, **PySpark**, **Python ML/DL** y herramientas de **ETL & Orquestación On-Premises** (Pentaho Data Integration, Apache NiFi y Control-M).

El proyecto resuelve dos frentes analíticos principales:
1. **Campañas de Marketing Bancario (`bank.csv`, Moro et al., 2014):** Identificación de patrones de conversión para optimizar futuras campañas de telemarketing y predecir la suscripción de depósitos a plazo (`deposit`: `yes`/`no`).
2. **Analítica Salarial (`ds_salaries.csv`):** Modelado dimensional y transaccional de roles y compensaciones en ciencia de datos, con auditoría automatizada mediante triggers y carga masiva.

---

## Arquitectura de la Solución

```text
[ Datasets: bank.csv / ds_salaries.csv ]
                   │
                   ├──► [ 2. ETL & Orquestación On-Prem ]
                   │      ├── Pentaho PDI (.ktr / .kjb)
                   │      ├── Apache NiFi (nifi_bank_ingestion_flow.json)
                   │      └── Control-M (controlm_bank_pipeline_job.xml)
                   │
                   ├──► [ 3. Big Data & Batch Distribuido ]
                   │      └── PySpark (spark_batch_processing.py / feature_engineering.py / spark_eda_bank.ipynb)
                   │
                   ├──► [ 4. Machine Learning & Deep Learning ]
                   │      └── scikit-learn / XGBoost / PyTorch ──► models/best_bank_model.pkl
                   │
                   └──► [ 1. Base de Datos SQL Server / Azure SQL ]
                          ├── Dimensiones y Hechos (DimCliente, FactCampaignContact, DimJobRole, FactSalaryRecord)
                          ├── Procedimientos Almacenados (sp_InsertBankContact, sp_CalculateCampaignKPIs, sp_UpsertSalaryAndStats)
                          └── Triggers de Auditoría (trg_AuditDepositChange, trg_AuditSalaryInUsdUpdate)
                                       ▲
                                       │
                        [ 5. Backend .NET Core 9 Web API ]
                          ├── BankSalaryEnterprise.Core (Entidades y DTOs)
                          ├── BankSalaryEnterprise.Infrastructure (Dapper, SqlClient, MLPredictionService, BulkImport)
                          └── BankSalaryEnterprise.API (CampaignController, OpenAPI v1, BankSalaryEnterprise.http)
```

---

## Estructura del Repositorio

```text
BankSalaryEnterprise/
├── README.md                                     # Documentación integral de la solución
├── BankSalaryEnterprise.sln                      # Solución principal (.NET 9 + Proyectos SQL DACPAC)
│
├── 1. Database/                                  # Capa de datos relacional y transaccional (T-SQL / DACPAC)
│   ├── 01_Create_DimJobRole/                     # Dimensión de roles laborales
│   ├── 02_Create_FactSalaryRecord/               # Tabla de hechos salariales
│   ├── 03_Create_AuditSalaryChanges/             # Auditoría de modificaciones salariales
│   ├── sp_InsertBankContact/                     # Inserción transaccional de cliente + contacto bancario
│   ├── sp_CalculateCampaignKPIs/                 # Cálculo de KPIs globales, por canal y por ocupación
│   ├── sp_UpsertSalaryAndStats/                  # Upsert y estadísticas salariales
│   └── trg_AuditSalaryInUsdUpdate/               # Trigger de auditoría sobre actualizaciones en USD
│
├── 2. ETL_Orchestration/                         # Ingesta, calidad de datos y calendarización batch
│   ├── Pentaho/
│   │   ├── tr_extract_transform_bank.ktr         # Transformación de lectura, validación de edad y carga
│   │   └── jb_main_etl_orchestration.kjb         # Job orquestador principal de Pentaho
│   ├── NiFi/
│   │   └── nifi_bank_ingestion_flow.json         # Flujo de ingesta y enrutamiento SQL en Apache NiFi
│   └── Control-M/
│       └── controlm_bank_pipeline_job.xml        # Definición de job batch y alertas en Control-M
│
├── 3. Spark_BigData/                             # Procesamiento distribuido y preparación de features
│   ├── notebooks/
│   │   └── spark_eda_bank.ipynb                  # Análisis exploratorio de datos (EDA) con PySpark
│   └── src/
│       ├── spark_batch_processing.py             # Limpieza distribuida y exportación a Parquet
│       └── feature_engineering.py                # Pipeline Spark ML (StringIndexer, OneHotEncoder, VectorAssembler)
│
├── 4. ML_DeepLearning/                           # Modelado predictivo, evaluación y artefactos serializados
│   ├── data/
│   │   ├── raw/                                  # bank.csv, ds_salaries.csv
│   │   └── processed/                            # processed_bank_data.parquet, ml_features.parquet
│   ├── models/
│   │   └── best_bank_model.pkl                   # Modelo entrenado + LabelEncoders serializados con joblib
│   └── src/
│       ├── train.py                              # Entrenamiento de clasificación y serialización del modelo
│       └── evaluate.py                           # Matriz de confusión, Classification Report y ROC-AUC
│
└── 5. Backend_DotNet/                            # Servicios REST empresariales en .NET Core 9
    ├── BankSalaryEnterprise.Core/
    │   ├── Entities/                             # Modelos de dominio (BankContact, etc.)
    │   └── DTOs/                                 # PredictionRequest, PredictionResult, SalaryRecordCsvDto
    ├── BankSalaryEnterprise.Infrastructure/
    │   ├── Repositories/                         # CampaignRepository (Dapper + Microsoft.Data.SqlClient)
    │   └── Services/                             # MLPredictionService (inferencia Python + heurística), SalaryBulkImportService
    └── BankSalaryEnterprise.API/
        ├── Controllers/
        │   └── CampaignController.cs             # Endpoints REST (/contacs, /kpis, /predict, /import-salaries)
        ├── Program.cs                            # Configuración DI, OpenAPI nativo (.NET 9) y CORS
        ├── appsettings.json                      # Cadena de conexión AzureSQLConnection y rutas del modelo ML
        └── BankSalaryEnterprise.http             # Colección de pruebas HTTP para JetBrains Rider / VS
```

---

## Descripción Detallada por Capa

### 1. Base de Datos y Lógica Transaccional (`1. Database`)
Diseñada para SQL Server / Azure SQL Database / Azure SQL Edge:
* **Tablas dimensionales y de hechos:**
  * `DimCliente`: Perfil demográfico y financiero (`Age`, `Job`, `Marital`, `Education`, `DefaultStatus`, `Balance`, `Housing`, `Loan`).
  * `FactCampaignContact`: Interacciones de telemarketing (`ContactType`, `ContactDay`, `ContactMonth`, `DurationSeconds`, `CampaignCount`, `PDays`, `PreviousCount`, `POutcome`, `DepositResult`).
  * `DimJobRole` y `FactSalaryRecord`: Estructura analítica para el dataset salarial (`ds_salaries.csv`).
* **Procedimientos Almacenados:**
  * `dbo.sp_InsertBankContact`: Inserta de manera atómica el cliente y el contacto en una transacción con manejo `TRY...CATCH`.
  * `dbo.sp_CalculateCampaignKPIs`: Devuelve 3 conjuntos de resultados: KPIs globales (total de contactos, éxitos, tasa de conversión %, duración promedio y saldo promedio), desglose por canal (`ContactType`) y ranking de conversión por profesión (`Job`).
  * `dbo.sp_UpsertSalaryAndStats`: Inserción/actualización y cálculo estadístico salarial.
* **Triggers de Auditoría:**
  * `trg_AuditDepositChange` / `trg_AuditSalaryInUsdUpdate`: Registran historial de cambios (`OldValue`, `NewValue`, `SYSTEM_USER`, timestamp) en tablas de auditoría.

### 2. ETL y Orquestación On-Premises (`2. ETL_Orchestration`)
* **Pentaho Data Integration (PDI):** `tr_extract_transform_bank.ktr` valida reglas de calidad (ej. `age >= 18`), castea tipos de datos y escribe en `dbo.FactCampaignContact`, orquestado por `jb_main_etl_orchestration.kjb`.
* **Apache NiFi:** `nifi_bank_ingestion_flow.json` define el flujo `GetFile` $\rightarrow$ `UpdateAttribute` (metadatos de auditoría) $\rightarrow$ `PutSQL` (inserción en lotes).
* **Control-M:** `controlm_bank_pipeline_job.xml` calendariza la ejecución batch mediante `kitchen.sh` y gestiona condiciones de salida y alertas ante fallos.

### 3. Big Data y Procesamiento Distribuido (`3. Spark_BigData`)
* **`spark_batch_processing.py`:** Aplica esquema explícito (`StructType`), depura nulos, normaliza edades, genera la variable objetivo binaria `deposit_binary`, calcula agregaciones por ocupación y exporta en formato columnar **Parquet**.
* **`feature_engineering.py`:** Construye un `Pipeline` de PySpark ML (`StringIndexer` $\rightarrow$ `OneHotEncoder` $\rightarrow$ `VectorAssembler`) para generar vectores listos para entrenamiento distribuido.
* **`spark_eda_bank.ipynb`:** Notebook interactivo de exploración estadística y visualización con PySpark, Pandas y Seaborn.

### 4. Machine Learning y Deep Learning (`4. ML_DeepLearning`)
* **`train.py`:** Entrena el clasificador supervisado sobre `bank.csv` (11,162 registros, 17 variables) codificando variables categóricas con `LabelEncoder` y guardando la tupla `(model, label_encoders)` en `models/best_bank_model.pkl`.
* **`evaluate.py`:** Evalúa el modelo serializado sobre el conjunto de prueba reportando **Matriz de Confusión**, **Precision / Recall / F1-Score** y **ROC-AUC**.

### 5. Web API Empresarial en .NET Core 9 (`5. Backend_DotNet`)
* **Arquitectura en Capas:** Separación limpia entre `Core`, `Infrastructure` y `API`.
* **Acceso a Datos:** `CampaignRepository` utiliza **Dapper** y `Microsoft.Data.SqlClient` para consultar contactos y ejecutar `dbo.sp_CalculateCampaignKPIs` con lectura múltiple (`QueryMultipleAsync`).
* **Scoring Híbrido (`MLPredictionService`):** Intenta ejecutar inferencia real invocando el modelo `models/best_bank_model.pkl` en Python; si el entorno no dispone del archivo o dependencias Python, aplica automáticamente una heurística calibrada de respaldo (`FallbackHeuristic`).

---

## Requisitos Previos

* **.NET SDK 9.0** (`dotnet --version`)
* **SQL Server / Azure SQL Edge** (local en Docker en `localhost:1433` o instancia en Azure SQL)
* **Python 3.10+** y **Java JDK 11/17** (para ejecución local de PySpark)
* **JetBrains Rider** o **Visual Studio / VS Code**

---

## Guía de Instalación y Ejecución

### Paso 1: Configurar la Base de Datos (SQL Server / Azure SQL Edge)
1. Asegúrate de tener levantada tu instancia de SQL Server (por ejemplo vía Docker en `localhost,1433`).
2. Ejecuta los scripts DDL, procedimientos almacenados y triggers de la carpeta `1. Database/` en tu base de datos de trabajo.
3. Configura la cadena de conexión en `5. Backend_DotNet/BankSalaryEnterprise.API/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "AzureSQLConnection": "Server=localhost,1433;Database=master;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=True;"
  },
  "MLModelSettings": {
    "ModelPath": "models/best_bank_model.pkl",
    "PythonExecutable": "python3"
  }
}
```

*(Opcional) Inserta un registro de prueba para validar los endpoints de consulta:*
```sql
EXEC dbo.sp_InsertBankContact
    @Age = 42, @Job = 'management', @Marital = 'married', @Education = 'tertiary',
    @DefaultStatus = 'no', @Balance = 1500, @Housing = 'yes', @Loan = 'no',
    @ContactType = 'cellular', @ContactDay = 15, @ContactMonth = 'may',
    @DurationSeconds = 320, @CampaignCount = 1, @PDays = -1, @PreviousCount = 0,
    @POutcome = 'unknown', @DepositResult = 'yes';
```

### Paso 2: Instalar Dependencias de Python y Entrenar el Modelo
```bash
pip install pyspark pyodbc sqlalchemy pandas numpy scikit-learn xgboost torch matplotlib seaborn joblib

# Generar datasets procesados y entrenar el modelo predictivo
python 3.\ Spark_BigData/src/spark_batch_processing.py
python 3.\ Spark_BigData/src/feature_engineering.py
python 4.\ ML_DeepLearning/src/train.py
python 4.\ ML_DeepLearning/src/evaluate.py
```

### Paso 3: Compilar y Ejecutar la Web API (.NET 9)
```bash
cd "5. Backend_DotNet"
dotnet restore
dotnet build
dotnet run --project BankSalaryEnterprise.API/BankSalaryEnterprise.API.csproj
```
La API quedará escuchando por defecto en `http://localhost:5266`.

---

## Referencia de Endpoints REST

| Método | Ruta | Descripción |
| :--- | :--- | :--- |
| `GET` | `/openapi/v1.json` | Devuelve la especificación OpenAPI v1 generada nativamente por .NET 9. |
| `GET` | `/api/Campaign/contacs?top=10` | Consulta los registros de contactos almacenados en `FactCampaignContact`. |
| `GET` | `/api/Campaign/kpis` | Ejecuta `dbo.sp_CalculateCampaignKPIs` y devuelve KPIs globales, por canal y por ocupación. |
| `POST` | `/api/Campaign/predict?persistToDb=false` | Evalúa el perfil de un cliente y devuelve probabilidad de suscripción (`yes`/`no`). |
| `POST` | `/api/Campaign/import-salaries?maxRows=100` | Ejecuta la carga masiva desde `ds_salaries.csv` hacia SQL Server mediante `SqlBulkCopy`. |

### Ejemplo de Petición de Predicción (`POST /api/Campaign/predict`)

```json
{
  "age": 42,
  "job": "management",
  "marital": "married",
  "education": "tertiary",
  "default": "no",
  "balance": 1500,
  "housing": "yes",
  "loan": "no",
  "contact": "cellular",
  "day": 15,
  "month": "may",
  "duration": 320,
  "campaign": 1,
  "pdays": -1,
  "previous": 0,
  "poutcome": "unknown"
}
```

---

## Notas Técnicas y Solución de Problemas Frecuentes

* **macOS (Apple Silicon / Intel) y `Microsoft.Data.SqlClient`:** Si aparece `PlatformNotSupportedException` al conectar con SQL Server, asegúrate de utilizar `Microsoft.Data.SqlClient` versión `5.2.2` o superior compatible en `BankSalaryEnterprise.Infrastructure` y tener instalado `openssl@3` (`brew install openssl@3`).
* **Certificados TLS en SQL Server Local / Docker:** Incluye siempre `TrustServerCertificate=True;` en `AzureSQLConnection` para entornos de desarrollo local.
* **Referencia del Dataset:** S. Moro, P. Cortez y P. Rita. *A Data-Driven Approach to Predict the Success of Bank Telemarketing*. Decision Support Systems, Elsevier, 62:22-31, junio de 2014.