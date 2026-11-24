import axios from 'axios'
import { useEffect, useMemo, useState } from 'react'
import { Link } from 'react-router-dom'
import backIcon from '../assets/figma/back.svg'
import { getApiErrorMessage } from '../services/auth'
import { getCurrentMenu } from '../services/menu'
import {
  generateShoppingList,
  getShoppingList,
  updateShoppingItem,
} from '../services/shopping'
import type { ApiCurrentMenu, ApiShoppingItem, ApiShoppingList } from '../types'

export function ShoppingListPage() {
  const [menu, setMenu] = useState<ApiCurrentMenu | null>(null)
  const [shoppingList, setShoppingList] = useState<ApiShoppingList | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [isGenerating, setIsGenerating] = useState(false)
  const [updatingItemId, setUpdatingItemId] = useState<number | null>(null)
  const [errorMessage, setErrorMessage] = useState('')

  useEffect(() => {
    let isMounted = true

    async function loadShoppingList() {
      setIsLoading(true)
      setErrorMessage('')

      try {
        const currentMenu = await getCurrentMenu()

        if (!isMounted) {
          return
        }

        setMenu(currentMenu)

        try {
          const currentList = await getShoppingList(currentMenu.id)

          if (isMounted) {
            setShoppingList(currentList)
          }
        } catch (error) {
          if (
            isMounted &&
            !(axios.isAxiosError(error) && error.response?.status === 404)
          ) {
            setErrorMessage(
              getApiErrorMessage(
                error,
                'No pudimos cargar tu lista de compras.',
              ),
            )
          }
        }
      } catch (error) {
        if (
          isMounted &&
          !(axios.isAxiosError(error) && error.response?.status === 404)
        ) {
          setErrorMessage(
            getApiErrorMessage(
              error,
              'No pudimos consultar tu menú semanal.',
            ),
          )
        }
      } finally {
        if (isMounted) {
          setIsLoading(false)
        }
      }
    }

    void loadShoppingList()

    return () => {
      isMounted = false
    }
  }, [])

  const groupedItems = useMemo(
    () => groupItemsByUnit(shoppingList?.items ?? []),
    [shoppingList?.items],
  )
  const purchasedCount =
    shoppingList?.items.filter((item) => item.comprado).length ?? 0
  const totalItems = shoppingList?.items.length ?? 0

  async function handleGenerate() {
    if (!menu) {
      return
    }

    setIsGenerating(true)
    setErrorMessage('')

    try {
      const generatedList = await generateShoppingList(menu.id)
      setShoppingList(generatedList)
    } catch (error) {
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos generar la lista. Revisa que tu menú tenga recetas asignadas.',
        ),
      )
    } finally {
      setIsGenerating(false)
    }
  }

  async function handleToggleItem(item: ApiShoppingItem) {
    if (!shoppingList) {
      return
    }

    const nextValue = !item.comprado
    setUpdatingItemId(item.id)
    setErrorMessage('')
    setShoppingList((current) =>
      current
        ? {
            ...current,
            items: current.items.map((currentItem) =>
              currentItem.id === item.id
                ? { ...currentItem, comprado: nextValue }
                : currentItem,
            ),
          }
        : current,
    )

    try {
      const updatedItem = await updateShoppingItem(
        shoppingList.id,
        item.id,
        nextValue,
      )
      setShoppingList((current) =>
        current
          ? {
              ...current,
              items: current.items.map((currentItem) =>
                currentItem.id === updatedItem.id ? updatedItem : currentItem,
              ),
            }
          : current,
      )
    } catch (error) {
      setShoppingList((current) =>
        current
          ? {
              ...current,
              items: current.items.map((currentItem) =>
                currentItem.id === item.id
                  ? { ...currentItem, comprado: item.comprado }
                  : currentItem,
              ),
            }
          : current,
      )
      setErrorMessage(
        getApiErrorMessage(
          error,
          'No pudimos actualizar el estado de este producto.',
        ),
      )
    } finally {
      setUpdatingItemId(null)
    }
  }

  if (isLoading) {
    return <ShoppingListState message="Cargando tu lista de compras…" />
  }

  return (
    <section className="min-h-screen bg-nutriplan-surface px-5 pb-12 pt-8 sm:px-8 lg:px-12 lg:pt-10">
      <div className="mx-auto max-w-5xl">
        <Link
          aria-label="Volver al inicio"
          className="inline-flex size-10 items-center justify-center rounded-full border border-nutriplan-border bg-white"
          to="/"
        >
          <img alt="" className="size-5" src={backIcon} />
        </Link>

        <div className="mt-6 flex flex-wrap items-end justify-between gap-5">
          <div>
            <p className="text-sm font-semibold uppercase tracking-[0.16em] text-nutriplan-secondary">
              Organización
            </p>
            <h1 className="mt-3 text-3xl font-bold leading-tight text-nutriplan-heading lg:text-4xl">
              Lista de compras
            </h1>
            <p className="mt-3 max-w-2xl text-base leading-7 text-nutriplan-muted">
              Reúne los ingredientes de tu menú semanal y marca lo que ya compraste.
            </p>
          </div>
          {shoppingList && totalItems > 0 && (
            <div className="rounded-xl border border-nutriplan-border bg-white px-4 py-3 text-sm text-nutriplan-muted">
              <strong className="text-nutriplan-heading">
                {purchasedCount} de {totalItems}
              </strong>{' '}
              productos comprados
            </div>
          )}
        </div>

        {errorMessage && (
          <div
            aria-live="polite"
            className="mt-6 rounded-xl border border-[#e7b6b6] bg-[#fff4f4] px-4 py-3 text-sm text-[#a32929]"
          >
            {errorMessage}
          </div>
        )}

        {!menu ? (
          <ShoppingListEmpty
            description="Genera primero un menú semanal para obtener sus ingredientes."
            linkLabel="Ir al menú semanal"
            linkTo="/menu-semanal"
            title="No hay un menú disponible"
          />
        ) : !shoppingList ? (
          <section className="mt-10 max-w-2xl rounded-2xl border border-dashed border-nutriplan-border bg-white p-8 text-center">
            <div className="mx-auto grid size-16 place-items-center rounded-full bg-nutriplan-selected-soft text-3xl">
              🛒
            </div>
            <h2 className="mt-5 text-2xl font-bold text-nutriplan-heading">
              Tu lista aún no está generada
            </h2>
            <p className="mx-auto mt-3 max-w-lg text-sm leading-6 text-nutriplan-muted">
              Crea una lista agrupada a partir de los ingredientes de tu menú actual.
            </p>
            <button
              className="auth-primary-button mx-auto mt-6 max-w-sm"
              disabled={isGenerating}
              onClick={() => void handleGenerate()}
              type="button"
            >
              {isGenerating ? 'Generando lista…' : 'Generar lista de compras'}
            </button>
          </section>
        ) : (
          <>
            {(shoppingList.esParcial ||
              shoppingList.menuIncompleto ||
              shoppingList.estaDesactualizada) && (
              <div className="mt-7 rounded-xl border border-[#ecd5a9] bg-[#fff9eb] px-4 py-3 text-sm leading-6 text-[#7b5a22]">
                {shoppingList.menuIncompleto &&
                  'El menú está incompleto; la lista puede ser parcial. '}
                {shoppingList.esParcial &&
                  'Algunos ingredientes pueden no estar disponibles. '}
                {shoppingList.estaDesactualizada &&
                  'El menú cambió después de generar esta lista; vuelve a generarla para sincronizarla.'}
              </div>
            )}

            {totalItems === 0 ? (
              <ShoppingListEmpty
                description="El menú actual no tiene ingredientes registrados."
                linkLabel="Ver menú semanal"
                linkTo="/menu-semanal"
                title="La lista está vacía"
              />
            ) : (
              <div className="mt-8 grid gap-6 md:grid-cols-2">
                {groupedItems.map((group) => (
                  <section
                    className="rounded-2xl border border-nutriplan-border bg-white p-5 shadow-[0_4px_14px_rgba(0,41,20,0.04)]"
                    key={group.unit}
                  >
                    <h2 className="text-lg font-bold text-nutriplan-heading">
                      {group.unit}
                    </h2>
                    <div className="mt-3 divide-y divide-[#e6ece5]">
                      {group.items.map((item) => (
                        <ShoppingItemRow
                          disabled={updatingItemId === item.id}
                          item={item}
                          key={item.id}
                          onToggle={() => void handleToggleItem(item)}
                        />
                      ))}
                    </div>
                  </section>
                ))}
              </div>
            )}
          </>
        )}
      </div>
    </section>
  )
}

function groupItemsByUnit(items: ApiShoppingItem[]) {
  const groups = new Map<string, ApiShoppingItem[]>()

  items.forEach((item) => {
    const currentItems = groups.get(item.unidadMedida) ?? []
    groups.set(item.unidadMedida, [...currentItems, item])
  })

  return [...groups.entries()].map(([unit, groupedItems]) => ({
    unit: `Por ${unit}`,
    items: groupedItems,
  }))
}

type ShoppingItemRowProps = {
  disabled: boolean
  item: ApiShoppingItem
  onToggle: () => void
}

function ShoppingItemRow({ disabled, item, onToggle }: ShoppingItemRowProps) {
  return (
    <label
      className={[
        'flex min-h-16 cursor-pointer items-center gap-3 py-3',
        disabled ? 'opacity-60' : '',
      ].join(' ')}
    >
      <input
        checked={item.comprado}
        className="size-5 accent-[#005037]"
        disabled={disabled}
        onChange={onToggle}
        type="checkbox"
      />
      <span
        className={[
          'min-w-0 flex-1 text-sm font-semibold',
          item.comprado
            ? 'text-nutriplan-muted line-through'
            : 'text-nutriplan-heading',
        ].join(' ')}
      >
        {item.alimentoNombre}
      </span>
      <span className="shrink-0 text-right text-sm text-nutriplan-muted">
        {item.cantidad} {item.unidadMedida}
      </span>
    </label>
  )
}

type ShoppingListEmptyProps = {
  description: string
  linkLabel: string
  linkTo: string
  title: string
}

function ShoppingListEmpty({
  description,
  linkLabel,
  linkTo,
  title,
}: ShoppingListEmptyProps) {
  return (
    <section className="mt-10 max-w-2xl rounded-2xl border border-dashed border-nutriplan-border bg-white p-8 text-center">
      <h2 className="text-2xl font-bold text-nutriplan-heading">{title}</h2>
      <p className="mt-3 text-sm leading-6 text-nutriplan-muted">{description}</p>
      <Link
        className="auth-primary-button mx-auto mt-6 max-w-sm"
        to={linkTo}
      >
        {linkLabel}
      </Link>
    </section>
  )
}

type ShoppingListStateProps = {
  message: string
}

function ShoppingListState({ message }: ShoppingListStateProps) {
  return (
    <section className="grid min-h-screen place-items-center bg-nutriplan-surface px-6 py-12 text-center">
      <div className="max-w-md">
        <div className="mx-auto grid size-14 place-items-center rounded-full bg-nutriplan-selected-soft text-2xl text-nutriplan-primary">
          …
        </div>
        <p className="mt-5 text-base leading-7 text-nutriplan-muted">{message}</p>
      </div>
    </section>
  )
}
