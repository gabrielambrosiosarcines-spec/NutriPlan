import { Navigate, Route, Routes } from 'react-router-dom'
import { AppLayout } from '../layouts/AppLayout'
import { DashboardLayout } from '../layouts/DashboardLayout'
import { OnboardingLayout } from '../layouts/OnboardingLayout'
import { HomePage } from '../pages/HomePage'
import { LoginPage } from '../pages/LoginPage'
import { NotFoundPage } from '../pages/NotFoundPage'
import { PreferencesPage } from '../pages/PreferencesPage'
import { ProfilePage } from '../pages/ProfilePage'
import { RegisterPage } from '../pages/RegisterPage'
import { RecipeDetailPage } from '../pages/RecipeDetailPage'
import { RecipesPage } from '../pages/RecipesPage'
import { ShoppingListPage } from '../pages/ShoppingListPage'
import { WeeklyMenuPage } from '../pages/WeeklyMenuPage'
import {
  CompletedOnboardingRoute,
  OnboardingRoute,
  ProtectedRoute,
  PublicOnlyRoute,
} from './RouteGuards'

export function AppRoutes() {
  return (
    <Routes>
      <Route element={<PublicOnlyRoute />}>
        <Route element={<AppLayout />}>
          <Route path="login" element={<LoginPage />} />
          <Route path="registro" element={<RegisterPage />} />
        </Route>
      </Route>

      <Route element={<ProtectedRoute />}>
        <Route element={<AppLayout />}>
          <Route element={<OnboardingRoute />}>
            <Route element={<OnboardingLayout />}>
              <Route
                path="configuracion-inicial"
                element={<PreferencesPage initialSetup />}
              />
            </Route>
          </Route>
          <Route element={<CompletedOnboardingRoute />}>
            <Route element={<DashboardLayout />}>
              <Route index element={<Navigate replace to="/dashboard" />} />
              <Route path="dashboard" element={<HomePage />} />
              <Route path="menu-semanal" element={<WeeklyMenuPage />} />
              <Route path="perfil" element={<ProfilePage />} />
              <Route path="preferencias" element={<PreferencesPage />} />
              <Route path="recetas" element={<RecipesPage />} />
              <Route path="recetas/:recipeId" element={<RecipeDetailPage />} />
              <Route path="lista-compras" element={<ShoppingListPage />} />
              <Route path="*" element={<NotFoundPage />} />
            </Route>
          </Route>
        </Route>
      </Route>
    </Routes>
  )
}
