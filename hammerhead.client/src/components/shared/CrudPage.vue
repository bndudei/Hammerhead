<template>
  <div>
    <div class="mb-6 flex items-center justify-between gap-4">
      <h2 class="text-[30px]">{{ pageTitle }}</h2>
      <Button
        v-if="!readOnly"
        label="Add New"
        icon="pi pi-plus"
        @click="showItemDialog()"
      />
    </div>

    <DataTable
      :value="items"
      dataKey="id"
      size="small"
      responsiveLayout="scroll"
      class="crud-table bg-surface"
    >
      <template v-for="col in config" :key="col.field">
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
            <Tag v-else-if="col.type === 'boolean'" :severity="slotProps.data[col.field] ? 'success' : 'danger'">
              {{ slotProps.data[col.field] ? "Yes" : "No" }}
            </Tag>
            <template v-else-if="col.type !== 'image'">{{ slotProps.data[col.field] }}</template>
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
              @click="showItemDialog(slotProps.data)"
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
    </DataTable>

    <Dialog
      v-model:visible="itemDialogVisible"
      :style="{ width: '28rem' }"
      :header="dialogTitle"
      :modal="true"
      class="crud-dialog p-fluid"
    >
      <div v-for="col in config" :key="col.field" class="field mb-5">
        <template v-if="!col.readonly && (!col.createOnly || !selectedItem.id)">
          <label :for="col.field" class="mb-2 block text-[15px] font-semibold">{{ col.header }}</label>

          <InputText
            v-if="col.type === 'text'"
            :id="col.field"
            :model-value="getTextValue(col.field)"
            @update:model-value="setFieldValue(col.field, $event?.trim() ?? '')"
            required
            autofocus
          />
          <InputNumber
            v-else-if="col.type === 'number'"
            :id="col.field"
            :model-value="getNumberValue(col.field)"
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <Select
            v-else-if="col.type === 'select'"
            :id="col.field"
            :model-value="getNumberValue(col.field)"
            :options="col.options"
            option-label="label"
            option-value="value"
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
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <ToggleSwitch
            v-else-if="col.type === 'boolean'"
            :id="col.field"
            :model-value="getBooleanValue(col.field)"
            @update:model-value="setFieldValue(col.field, $event)"
          />
          <input
            v-else-if="col.type === 'file'"
            :id="col.field"
            type="file"
            :accept="col.accept"
            @change="setFileValue(col.field, $event)"
          />
        </template>
      </div>
      <small v-if="validationError" class="flex items-center gap-2 text-bad">
        <i class="pi pi-exclamation-circle" aria-hidden="true"></i>
        {{ validationError }}
      </small>

      <template #footer>
        <Button label="Cancel" icon="pi pi-times" text @click="hideItemDialog" />
        <Button label="Save" icon="pi pi-check" @click="saveItem" />
      </template>
    </Dialog>
  </div>
</template>

<script setup lang="ts" generic="T extends object">
import { computed, ref } from "vue";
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

interface CrudColumn {
  field: string;
  header: string;
  type?: string;
  sortable?: boolean;
  readonly?: boolean;
  formOnly?: boolean;
  createOnly?: boolean;
  requiredOnCreate?: boolean;
  accept?: string;
  altField?: string;
  options?: Array<{ label: string; value: string | number }>;
}

type CrudValue = string | number | boolean | File | number[] | null | undefined;
type CrudRecord = Record<string, CrudValue> & { id?: number | string };

const props = withDefaults(defineProps<{
  pageTitle?: string;
  items: T[];
  config: CrudColumn[];
  readOnly?: boolean;
}>(), {
  pageTitle: "",
  readOnly: true,
});

const emit = defineEmits<{
  save: [item: T];
  delete: [item: T];
}>();

const itemDialogVisible = ref(false);
const selectedItem = ref<CrudRecord>({});
const validationError = ref("");
const confirm = useConfirm();

const dialogTitle = computed(() => (selectedItem.value.id ? "Edit Item" : "Add Item"));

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
  return Array.isArray(value) ? value.filter((item): item is number => typeof item === "number") : [];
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

const setFieldValue = (field: string, value: CrudValue) => {
  selectedItem.value[field] = value;
};

const hideItemDialog = () => {
  itemDialogVisible.value = false;
  validationError.value = "";
};

const showItemDialog = (item?: T) => {
  validationError.value = "";
  if (item) {
    selectedItem.value = Object.assign({}, item) as CrudRecord;
  } else {
    selectedItem.value = props.config.reduce<CrudRecord>((newItem, col) => {
      newItem[col.field] =
        col.type === "boolean" ? false : col.type === "number" ? 0 : col.type === "file" ? null : "";
      return newItem;
    }, {});
  }
  itemDialogVisible.value = true;
};

const setFileValue = (field: string, event: Event) => {
  if (!(event.target instanceof HTMLInputElement)) {
    return;
  }
  selectedItem.value[field] = event.target.files?.[0] ?? null;
  validationError.value = "";
};

const saveItem = () => {
  const nameValue = selectedItem.value.name;
  const missingRequiredText = props.config.find(
    (col) =>
      col.type === "text" &&
      col.field === "name" &&
      (typeof nameValue !== "string" || !nameValue.trim()),
  );
  if (missingRequiredText) {
    validationError.value = `${missingRequiredText.header} is required.`;
    return;
  }

  const missingRequiredFile = props.config.find(
    (col) =>
      col.type === "file" &&
      col.requiredOnCreate &&
      !selectedItem.value.id &&
      !selectedItem.value[col.field],
  );
  if (missingRequiredFile) {
    validationError.value = `${missingRequiredFile.header} is required.`;
    return;
  }

  emit("save", { ...selectedItem.value } as T);
  hideItemDialog();
};

const confirmDeleteItem = (item: T) => {
  selectedItem.value = Object.assign({}, item) as CrudRecord;
  const name = getItemName(selectedItem.value);
  confirm.require({
    message: `Delete ${props.pageTitle === "Projects" ? "project" : "item"} '${name}'? This cannot be undone.`,
    header: "Confirm deletion",
    icon: "pi pi-exclamation-triangle",
    acceptLabel: "Delete",
    rejectLabel: "Cancel",
    acceptClass: "p-button-danger",
    accept: () => {
      emit("delete", { ...selectedItem.value } as T);
    },
  });
};
</script>

<style scoped>
:deep(.crud-table) {
  border: 1px solid var(--color-line);
  border-radius: 4px;
  overflow: hidden;
}

:deep(.p-datatable-header),
:deep(.p-datatable-thead > tr > th) {
  background: var(--color-surface);
  color: var(--color-muted);
  font-size: 14px;
  font-weight: 600;
  border-bottom: 1px solid var(--color-line);
  padding: 12px 16px;
}

:deep(.p-datatable-tbody > tr > td) {
  font-size: 15px;
  border-bottom: 1px solid var(--color-line);
  padding: 12px 16px;
}

:deep(.p-datatable-tbody > tr:last-child > td) {
  border-bottom: 0;
}

:deep(.actions-column .p-datatable-column-header-content) {
  justify-content: flex-end;
}

:deep(.p-datatable-tbody > tr:hover) {
  background: var(--color-surface);
}

:deep(.crud-dialog) {
  background: var(--color-surface);
  border: 1px solid var(--color-line);
  border-radius: 4px;
}

:deep(.p-dialog-title) {
  font-family: var(--font-display);
  font-size: 1.25rem;
  font-weight: 600;
  color: var(--color-ink);
}

:deep(.p-inputtext),
:deep(.p-select),
:deep(.p-multiselect),
:deep(.p-inputnumber-input) {
  min-height: 44px;
  background: var(--color-bg);
  border-color: var(--color-line);
  border-radius: 4px;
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
  background: var(--color-bg);
}

.delete-action:hover {
  background: var(--color-bad-bg);
  color: var(--color-bad);
}
</style>
