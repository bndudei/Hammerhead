<template>
  <div>
    <div class="mb-6 flex items-center justify-between gap-4">
      <h2 class="text-[30px]">{{ pageTitle }}</h2>
      <Button
        v-if="showAddButton && !readOnly"
        label="Add New"
        icon="pi pi-plus"
        @click="showItemDialog(undefined, $event)"
      />
    </div>

    <DataTable
      :value="items"
      dataKey="id"
      size="small"
      scrollable
      :loading="loading"
      class="crud-table bg-panel"
    >
      <template v-for="col in config" :key="col.key ?? col.field">
        <Column
          v-if="!col.formOnly"
          :field="col.field"
          :header="col.header"
          :sortable="col.sortable"
        >
          <template #body="slotProps">
            <img
              v-if="col.type === 'image' && slotProps.data[col.field]"
              :src="slotProps.data[col.field]"
              :alt="col.altField ? slotProps.data[col.altField] : col.header"
              class="h-[42px] w-[56px] rounded-sm object-cover"
              loading="lazy"
            />
            <span
              v-else-if="col.type === 'status'"
              class="status-label"
              :class="getStatusClass(slotProps.data[col.field])"
            >
              {{ slotProps.data[col.field] || "Unknown" }}
            </span>
            <Tag
              v-else-if="col.type === 'boolean'"
              :severity="slotProps.data[col.field] ? 'success' : 'danger'"
            >
              {{ slotProps.data[col.field] ? "Yes" : "No" }}
            </Tag>
            <div v-else-if="col.type === 'tags'" class="flex flex-wrap gap-1">
              <Tag v-for="name in getTagNames(col, slotProps.data[col.field])" :key="name">
                {{ name }}
              </Tag>
              <span
                v-if="getTagNames(col, slotProps.data[col.field]).length === 0"
                class="text-muted"
              >
                No tags
              </span>
            </div>
            <template v-else-if="col.type !== 'image'">
              {{ slotProps.data[col.field] }}
            </template>
          </template>
        </Column>
      </template>

      <Column
        v-if="!readOnly"
        :exportable="false"
        header-class="actions-column"
        body-class="actions-column"
        :body-style="{ textAlign: 'right' }"
        style="min-width: 7rem"
      >
        <template #header>
          <span class="w-full text-right">Actions</span>
        </template>
        <template #body="slotProps">
          <div class="flex justify-end gap-1">
            <Button
              v-tooltip.top="'Edit'"
              title="Edit"
              icon="pi pi-pencil"
              text
              rounded
              class="crud-action edit-action"
              :aria-label="`Edit ${getItemName(slotProps.data)}`"
              @click="showItemDialog(slotProps.data, $event)"
            />
            <Button
              v-tooltip.top="'Delete'"
              title="Delete"
              icon="pi pi-trash"
              text
              rounded
              class="crud-action delete-action"
              :aria-label="`Delete ${getItemName(slotProps.data)}`"
              @click="confirmDeleteItem(slotProps.data)"
            />
          </div>
        </template>
      </Column>

      <template #empty>
        <div class="empty-state">
          <i class="pi pi-inbox text-[2rem]" aria-hidden="true"></i>
          <p>No {{ pluralItemLabel }} yet</p>
        </div>
      </template>
    </DataTable>

    <Dialog
      v-model:visible="itemDialogVisible"
      :style="{ width: 'min(40rem, 95vw)' }"
      :breakpoints="{ '640px': '95vw' }"
      :modal="true"
      :close-on-escape="!isDirty"
      :dismissable-mask="false"
      class="crud-dialog"
      aria-labelledby="crud-dialog-title"
      @update:visible="handleDialogVisibility"
    >
      <template #header>
        <span id="crud-dialog-title">{{ dialogTitle }}</span>
      </template>

      <div v-for="col in formColumns" :key="col.key ?? col.field" class="field mb-5">
        <div v-if="col.type === 'image' && col.formVisible" class="form-preview">
          <img
            v-if="getTextValue(col.field)"
            :src="getTextValue(col.field)"
            :alt="col.altField ? getTextValue(col.altField) : col.header"
          />
          <p class="text-sm text-muted">
            The file cannot be replaced. Only the Primary flag can be changed.
          </p>
        </div>

        <template v-else-if="!col.readonly">
          <label :for="col.field" class="mb-2 block text-[15px] font-semibold">
            {{ col.header }}
            <span v-if="col.required || col.requiredOnCreate" aria-hidden="true">*</span>
          </label>

          <InputText
            v-if="col.type === 'text'"
            :id="col.field"
            :model-value="getTextValue(col.field)"
            :autofocus="col.field === firstEditableColumn?.field"
            :aria-invalid="Boolean(fieldErrors[col.field])"
            :aria-describedby="fieldErrors[col.field] ? `${col.field}-error` : undefined"
            fluid
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <InputNumber
            v-else-if="col.type === 'number'"
            :id="col.field"
            :model-value="getNumberValue(col.field)"
            :autofocus="col.field === firstEditableColumn?.field"
            :aria-invalid="Boolean(fieldErrors[col.field])"
            :aria-describedby="fieldErrors[col.field] ? `${col.field}-error` : undefined"
            fluid
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <Select
            v-else-if="col.type === 'select'"
            :id="col.field"
            :model-value="getNumberValue(col.field)"
            :options="col.options"
            option-label="label"
            option-value="value"
            :autofocus="col.field === firstEditableColumn?.field"
            :aria-invalid="Boolean(fieldErrors[col.field])"
            :aria-describedby="fieldErrors[col.field] ? `${col.field}-error` : undefined"
            fluid
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <MultiSelect
            v-else-if="col.type === 'multiselect'"
            :id="col.field"
            :model-value="getNumberArrayValue(col.field)"
            :options="col.options"
            option-label="label"
            option-value="value"
            display="chip"
            :autofocus="col.field === firstEditableColumn?.field"
            :aria-invalid="Boolean(fieldErrors[col.field])"
            :aria-describedby="fieldErrors[col.field] ? `${col.field}-error` : undefined"
            fluid
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <ToggleSwitch
            v-else-if="col.type === 'boolean'"
            :id="col.field"
            :model-value="getBooleanValue(col.field)"
            :aria-invalid="Boolean(fieldErrors[col.field])"
            :aria-describedby="fieldErrors[col.field] ? `${col.field}-error` : undefined"
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <ImageDropZone
            v-else-if="col.type === 'file'"
            :model-value="getFileValue(col.field)"
            :accept="col.accept"
            :max-bytes="col.maxBytes ?? 5 * 1024 * 1024"
            @update:model-value="setFieldValue(col.field, $event)"
          />

          <small
            v-if="fieldErrors[col.field]"
            :id="`${col.field}-error`"
            class="field-error"
            role="alert"
          >
            {{ fieldErrors[col.field] }}
          </small>
        </template>
      </div>

      <template #footer>
        <Button label="Cancel" icon="pi pi-times" text @click="hideItemDialog" />
        <Button label="Save" icon="pi pi-check" @click="saveItem" />
      </template>
    </Dialog>
  </div>
</template>

<script setup lang="ts" generic="T extends object">
import { computed, nextTick, ref } from "vue";
import Button from "primevue/button";
import Column from "primevue/column";
import DataTable from "primevue/datatable";
import Dialog from "primevue/dialog";
import InputNumber from "primevue/inputnumber";
import InputText from "primevue/inputtext";
import MultiSelect from "primevue/multiselect";
import Select from "primevue/select";
import Tag from "primevue/tag";
import ToggleSwitch from "primevue/toggleswitch";
import { useConfirm } from "primevue/useconfirm";
import ImageDropZone from "./ImageDropZone.vue";

type CrudColumnType =
  | "text"
  | "number"
  | "select"
  | "multiselect"
  | "boolean"
  | "file"
  | "image"
  | "status"
  | "tags";

interface CrudColumn {
  key?: string;
  field: string;
  header: string;
  type?: CrudColumnType;
  sortable?: boolean;
  readonly?: boolean;
  formOnly?: boolean;
  formVisible?: boolean;
  createOnly?: boolean;
  required?: boolean;
  requiredOnCreate?: boolean;
  accept?: string;
  maxBytes?: number;
  altField?: string;
  options?: Array<{ label: string; value: string | number }>;
}

type CrudValue = string | number | boolean | File | number[] | null | undefined;
type CrudRecord = Record<string, CrudValue> & { id?: number | string };

const props = withDefaults(
  defineProps<{
    pageTitle?: string;
    items: T[];
    config: CrudColumn[];
    readOnly?: boolean;
    loading?: boolean;
    itemLabel?: string;
    itemLabelPlural?: string;
    showAddButton?: boolean;
  }>(),
  {
    pageTitle: "",
    readOnly: true,
    loading: false,
    itemLabel: "item",
    itemLabelPlural: "",
    showAddButton: true,
  },
);

const emit = defineEmits<{
  save: [item: T];
  delete: [item: T];
}>();

const itemDialogVisible = ref(false);
const selectedItem = ref<CrudRecord>({});
const fieldErrors = ref<Record<string, string>>({});
const isDirty = ref(false);
const triggerElement = ref<HTMLElement | null>(null);
const confirm = useConfirm();

const pluralItemLabel = computed(() => props.itemLabelPlural || `${props.itemLabel}s`);
const dialogTitle = computed(() =>
  selectedItem.value.id
    ? `Edit ${capitalize(props.itemLabel)}`
    : `Add ${capitalize(props.itemLabel)}`,
);

const formColumns = computed(() =>
  props.config.filter((col) => {
    const visibleInForm = col.formVisible || !col.readonly;
    return visibleInForm && (!col.createOnly || !selectedItem.value.id);
  }),
);

const firstEditableColumn = computed(() =>
  formColumns.value.find((col) => !col.readonly && col.type !== "image"),
);

const capitalize = (value: string) => value.charAt(0).toUpperCase() + value.slice(1);

const getTextValue = (field: string) => {
  const value = selectedItem.value[field];
  return typeof value === "string" ? value : "";
};

const getNumberValue = (field: string) => {
  const value = selectedItem.value[field];
  return typeof value === "number" ? value : null;
};

const getBooleanValue = (field: string) => selectedItem.value[field] === true;

const getNumberArrayValue = (field: string) => {
  const value = selectedItem.value[field];
  return Array.isArray(value)
    ? value.filter((item): item is number => typeof item === "number")
    : [];
};

const getFileValue = (field: string) => {
  const value = selectedItem.value[field];
  return value instanceof File ? value : null;
};

const getItemName = (item: CrudRecord) => {
  const name = item.name;
  return typeof name === "string" && name ? name : "item";
};

const getStatusClass = (status: unknown) => {
  const value = typeof status === "string" ? status.toLowerCase() : "";
  if (value.includes("complete")) return "status-ok";
  if (value.includes("progress")) return "status-warn";
  if (value.includes("error") || value.includes("cancel")) return "status-bad";
  return "status-unknown";
};

const getTagNames = (col: CrudColumn, value: CrudValue) => {
  if (!Array.isArray(value)) return [];
  const selectedIds = new Set(value.filter((item): item is number => typeof item === "number"));
  return (col.options ?? [])
    .filter((option) => selectedIds.has(Number(option.value)))
    .map((option) => option.label);
};

const setFieldValue = (field: string, value: CrudValue) => {
  selectedItem.value[field] = value;
  fieldErrors.value[field] = "";
  isDirty.value = true;
};

const hideItemDialog = () => {
  itemDialogVisible.value = false;
  fieldErrors.value = {};
  isDirty.value = false;
  nextTick(() => triggerElement.value?.focus());
};

const handleDialogVisibility = (visible: boolean) => {
  if (!visible) {
    hideItemDialog();
  }
};

const cloneRecord = (item: T) => {
  const clone = { ...item } as CrudRecord;
  for (const [field, value] of Object.entries(clone)) {
    if (Array.isArray(value)) {
      clone[field] = [...value] as number[];
    }
  }
  return clone;
};

const showItemDialog = (item?: T, trigger?: Event | HTMLElement) => {
  fieldErrors.value = {};
  isDirty.value = false;
  triggerElement.value =
    trigger instanceof HTMLElement
      ? trigger
      : trigger?.currentTarget instanceof HTMLElement
        ? trigger.currentTarget
        : null;

  if (item) {
    selectedItem.value = cloneRecord(item);
  } else {
    selectedItem.value = props.config.reduce<CrudRecord>((newItem, col) => {
      if (col.type === "boolean") {
        newItem[col.field] = false;
      } else if (col.type === "number" || col.type === "select") {
        newItem[col.field] = null;
      } else if (col.type === "multiselect" || col.type === "tags") {
        newItem[col.field] = [];
      } else if (col.type === "file") {
        newItem[col.field] = null;
      } else {
        newItem[col.field] = "";
      }
      return newItem;
    }, {});
  }
  itemDialogVisible.value = true;
};

const isMissingRequired = (col: CrudColumn) => {
  const value = selectedItem.value[col.field];
  if (col.type === "text") return typeof value !== "string" || !value.trim();
  if (col.type === "number") return typeof value !== "number";
  if (col.type === "select") return typeof value !== "number" || value <= 0;
  if (col.type === "multiselect" || col.type === "tags") {
    return !Array.isArray(value) || value.length === 0;
  }
  return value === null || value === undefined || value === "";
};

const saveItem = () => {
  const errors: Record<string, string> = {};

  for (const col of formColumns.value) {
    if (col.required && isMissingRequired(col)) {
      errors[col.field] = `${col.header} is required.`;
    }
    if (col.requiredOnCreate && !selectedItem.value.id && !getFileValue(col.field)) {
      errors[col.field] = `${col.header} is required.`;
    }
  }

  if (Object.keys(errors).length > 0) {
    fieldErrors.value = errors;
    return;
  }

  for (const col of props.config) {
    if (col.type === "text") {
      const value = selectedItem.value[col.field];
      if (typeof value === "string") {
        selectedItem.value[col.field] = value.trim();
      }
    }
  }

  emit("save", { ...selectedItem.value } as T);
  hideItemDialog();
};

const confirmDeleteItem = (item: T) => {
  const record = item as CrudRecord;
  const name = getItemName(record);
  confirm.require({
    message: `Delete ${props.itemLabel} "${name}"? This cannot be undone.`,
    header: `Delete ${capitalize(props.itemLabel)}`,
    icon: "pi pi-exclamation-triangle",
    acceptLabel: "Delete",
    rejectLabel: "Cancel",
    acceptProps: { severity: "danger" },
    rejectProps: { text: true, severity: "secondary" },
    defaultFocus: "reject",
    accept: () => {
      emit("delete", item);
    },
  });
};

defineExpose({ showItemDialog });
</script>

<style scoped>
:deep(.crud-table) {
  border: 1px solid var(--color-line);
  border-radius: var(--radius-md);
  overflow: hidden;
  box-shadow: var(--shadow-card);
}

:deep(.p-datatable-header),
:deep(.p-datatable-thead > tr > th) {
  background: var(--color-bg);
  color: var(--color-muted);
  font-size: 14px;
  font-weight: 600;
  border-bottom: 1px solid var(--color-line);
  padding: 12px 16px;
}

:deep(.p-datatable-tbody > tr > td) {
  background: var(--color-panel);
  font-size: 15px;
  border-bottom: 1px solid var(--color-line);
  padding: 12px 16px;
}

:deep(.p-datatable-tbody > tr:nth-child(even) > td) {
  background: var(--color-surface);
}

:deep(.p-datatable-tbody > tr:last-child > td) {
  border-bottom: 0;
}

:deep(.actions-column .p-datatable-column-header-content) {
  justify-content: flex-end;
}

:deep(.p-datatable-tbody > tr:hover > td) {
  background: var(--color-hover);
}

.form-preview {
  display: grid;
  gap: 0.75rem;
}

.form-preview img {
  width: 100%;
  max-height: 280px;
  object-fit: contain;
  border: 1px solid var(--color-line);
  border-radius: var(--radius-md);
  background: var(--color-surface);
}

.field-error {
  display: block;
  margin-top: 0.375rem;
  color: var(--color-bad);
  font-weight: 600;
}

.empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 0.75rem;
  min-height: 180px;
  color: var(--color-muted);
}

.status-label {
  display: inline-flex;
  border-radius: 2px;
  padding: 2px 10px;
  font-size: 14px;
  font-weight: 600;
}

.status-ok {
  color: var(--color-ok);
  background: var(--color-ok-bg);
}

.status-warn {
  color: var(--color-warn);
  background: var(--color-warn-bg);
}

.status-bad {
  color: var(--color-bad);
  background: var(--color-bad-bg);
}

.status-unknown {
  color: var(--color-ink);
  background: var(--color-line);
}

.crud-action {
  min-width: 2.75rem;
  min-height: 2.75rem;
}

:deep(.crud-action .p-button-icon) {
  font-size: 1.125rem;
}

.edit-action {
  color: var(--color-action-edit);
}

.delete-action {
  color: var(--color-bad);
}

.crud-action:hover {
  background: var(--color-hover);
}

.delete-action:hover {
  background: var(--color-bad-bg);
  color: var(--color-bad);
}
</style>
