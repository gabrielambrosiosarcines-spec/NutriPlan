export type ApiErrorResponse = {
  error?: string
  errors?: string[] | Record<string, string[]>
}

export type AuthUser = {
  id: string
  email: string
}

export type LoginRequest = {
  email: string
  password: string
}

export type RegisterRequest = {
  email: string
  password: string
  name: string
}

export type ChangePasswordRequest = {
  contrasenaActual: string
  nuevaContrasena: string
  confirmacionNuevaContrasena: string
}

export type LoginResponse = {
  token: string
  expiraEnUtc: string
  usuario: AuthUser
}

export type AuthSession = {
  token: string
  expiresAt: string
  user: AuthUser
}

export type AuthContextValue = {
  isAuthenticated: boolean
  session: AuthSession | null
  login: (request: LoginRequest) => Promise<void>
  loginWithResponse: (response: LoginResponse) => void
  register: (request: RegisterRequest) => Promise<void>
  logout: () => void
}

export type ApiPreference = {
  id: number
  nombre: string
  descripcion?: string | null
}

export type ApiFoodPreference = {
  id: number
  nombre: string
}

export type ApiFood = {
  id: number
  nombre: string
}

export type ApiExcludedFood = {
  id: number
  nombre: string
}

export type ApiProfile = {
  usuarioId: string
  nombre: string
  presupuestoDiario: number | null
  onboardingCompletado: boolean
  tieneFotoPerfil: boolean
  fotoPerfilActualizadaEnUtc: string | null
}

export type UpdateProfileRequest = {
  nombre: string
  presupuestoDiario: number
}

export type ApiMenuMeal = {
  id: number
  fecha: string
  tipoComida: 'Desayuno' | 'Almuerzo' | 'Cena' | 'Merienda'
  estado: 'Asignada' | 'NoAsignada'
  recetaId: number | null
  recetaNombre: string | null
  costoPorPorcion: number | null
  tiempoPreparacionMinutos: number | null
  motivoNoAsignacion: string | null
  fueRegenerada: boolean
  fueRepetidaPorFaltaDeAlternativas: boolean
}

export type ApiMenuDay = {
  fecha: string
  costoTotalDia: number
  esCostoParcial: boolean
  comidas: ApiMenuMeal[]
}

export type ApiCurrentMenu = {
  id: number
  fechaInicio: string
  fechaFin: string
  estado: 'Activo' | 'Incompleto' | 'Historico'
  presupuestoDiario: number
  costoTotal: number
  esCostoParcial: boolean
  comidasNoAsignadas: number
  generadoEnUtc: string
  dias: ApiMenuDay[]
  advertencias: string[]
}

export type ApiRecipe = {
  id: number
  nombre: string
  descripcion: string
  tiempoPreparacionMinutos: number | null
  porciones: number
  costoEstimado: number | null
  tipoComida: 'Desayuno' | 'Almuerzo' | 'Cena' | 'Merienda'
}

export type ApiRecipeIngredient = {
  alimentoId: number
  alimentoNombre: string
  cantidad: number
  unidadMedida: string
}

export type ApiRecipeDetail = ApiRecipe & {
  instrucciones: string
  ingredientes: ApiRecipeIngredient[]
}

export type ApiShoppingItem = {
  id: number
  alimentoId: number
  alimentoNombre: string
  cantidad: number
  unidadMedida: string
  comprado: boolean
}

export type ApiShoppingList = {
  id: number
  menuSemanalId: number
  versionMenuGenerada: number
  esParcial: boolean
  menuIncompleto: boolean
  estaDesactualizada: boolean
  generadaEnUtc: string
  actualizadaEnUtc: string
  items: ApiShoppingItem[]
}

export type PlaceholderPageProps = {
  title: string
  description: string
}

export type MealIcon = 'sun' | 'fork' | 'moon'

export type DashboardMeal = {
  id: string
  name: string
  icon: MealIcon
  status: 'completed' | 'pending'
  statusLabel: string
}

export type QuickAccess = {
  label: string
  to: string
  icon: 'calendar' | 'chef' | 'cart'
}

export type PreferenceFood = {
  id: string
  label: string
  emoji: string
}

export type ExcludedFood = {
  id: string
  label: string
}

export type PreferencesDemo = {
  foods: PreferenceFood[]
  selectedFoodIds: string[]
  excludedFoods: ExcludedFood[]
  dailyBudget: number
}

export type RecipeCategory = 'breakfast' | 'lunch' | 'dinner'

export type RecipeDemo = {
  id: string
  title: string
  description: string
  category: RecipeCategory
  timeMinutes: number
  difficulty: string
  image: string
  favorite: boolean
}

export type WeekdayId = 'lun' | 'mar' | 'mie' | 'jue' | 'vie' | 'sab' | 'dom'

export type WeeklyMeal = {
  id: string
  name: 'Desayuno' | 'Almuerzo' | 'Cena'
  time: string
  title: string
  image: string
}

export type WeeklyMenuDay = {
  id: WeekdayId
  label: string
  meals: WeeklyMeal[]
}

export type ProfileRowIcon =
  | 'user'
  | 'budget'
  | 'preferences'
  | 'restrictions'

export type ProfileInfoRow = {
  id: string
  label: string
  value: string
  icon: ProfileRowIcon
  showArrow: boolean
}

export type ProfileDemo = {
  fullName: string
  description: string
  avatar: string
  infoRows: ProfileInfoRow[]
}
