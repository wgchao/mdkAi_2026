<template>
  <div class="consumable-info-container">
    <h2>耗材信息管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="耗材名称">
          <el-input v-model="searchForm.name" placeholder="请输入耗材名称"></el-input>
        </el-form-item>
        <el-form-item label="分类">
          <el-select v-model="searchForm.category" placeholder="请选择分类" style="width: 180px;">
            <el-option label="全部" value=""></el-option>
            <el-option label="活检器械" value="biopsy"></el-option>
            <el-option label="注射器械" value="injection"></el-option>
            <el-option label="内镜配件" value="endoscopy"></el-option>
            <el-option label="消毒用品" value="disinfection"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
          <el-button type="success" @click="exportToExcel">导出</el-button>
          <el-button type="primary" @click="handleAdd">新增耗材</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="consumableList" style="width: 100%" @row-dblclick="handleEdit">
        <el-table-column prop="Id" label="耗材ID" width="100"></el-table-column>
        <el-table-column prop="Name" label="耗材名称"></el-table-column>
        <el-table-column label="分类" width="120">
          <template #default="scope">
            {{ categoryMap[scope.row.Category] || scope.row.Category }}
          </template>
        </el-table-column>
        <el-table-column prop="Specification" label="规格型号" width="150"></el-table-column>
        <el-table-column prop="Unit" label="单位" width="80"></el-table-column>
        <el-table-column prop="Manufacturer" label="制造商" width="150"></el-table-column>
        <el-table-column prop="MinStock" label="最小库存" width="100"></el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(scope.row.Id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="pageSize"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        class="mt-4"
      ></el-pagination>
    </el-card>
    
    <!-- 新增/编辑对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogType === 'add' ? '新增耗材' : '编辑耗材'"
      width="500px"
      :close-on-click-modal="false"
    >
      <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
        <el-form-item label="耗材编码" prop="Code">
          <el-input v-model="form.Code" placeholder="请输入耗材编码"></el-input>
        </el-form-item>
        <el-form-item label="耗材名称" prop="Name">
          <el-input v-model="form.Name" placeholder="请输入耗材名称"></el-input>
        </el-form-item>
        <el-form-item label="分类" prop="Category">
          <el-select v-model="form.Category" placeholder="请选择分类" style="width: 100%;">
            <el-option label="活检器械" value="biopsy"></el-option>
            <el-option label="注射器械" value="injection"></el-option>
            <el-option label="内镜配件" value="endoscopy"></el-option>
            <el-option label="消毒用品" value="disinfection"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="规格型号" prop="Specification">
          <el-input v-model="form.Specification" placeholder="请输入规格型号"></el-input>
        </el-form-item>
        <el-form-item label="单位" prop="Unit">
          <el-input v-model="form.Unit" placeholder="请输入单位"></el-input>
        </el-form-item>
        <el-form-item label="生产厂家" prop="Manufacturer">
          <el-input v-model="form.Manufacturer" placeholder="请输入生产厂家"></el-input>
        </el-form-item>
        <el-form-item label="最小库存" prop="MinStock">
          <el-input v-model.number="form.MinStock" type="number" placeholder="请输入最小库存"></el-input>
        </el-form-item>
        <el-form-item label="最大库存" prop="MaxStock">
          <el-input v-model.number="form.MaxStock" type="number" placeholder="请输入最大库存"></el-input>
        </el-form-item>
        <el-form-item label="预警库存" prop="WarningStock">
          <el-input v-model.number="form.WarningStock" type="number" placeholder="请输入预警库存"></el-input>
        </el-form-item>
      </el-form>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="dialogVisible = false">取消</el-button>
          <el-button type="primary" @click="handleSubmit">确定</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import * as XLSX from 'xlsx'
import request from '../../utils/request'

// 分类映射，用于将英文分类值转换为中文显示
const categoryMap = {
  biopsy: '活检器械',
  injection: '注射器械',
  endoscopy: '内镜配件',
  disinfection: '消毒用品'
}

const searchForm = reactive({
  name: '',
  category: ''
})

const consumableList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

// 对话框状态
const dialogVisible = ref(false)
const dialogType = ref('add')

// 表单数据
const form = reactive({
  Id: '',
  Code: '',
  Name: '',
  Category: '',
  Specification: '',
  Unit: '',
  Manufacturer: '',
  MinStock: 0,
  MaxStock: 0,
  WarningStock: 0
})

// 表单验证规则
const rules = {
  Code: [
    { required: true, message: '请输入耗材编码', trigger: 'blur' }
  ],
  Name: [
    { required: true, message: '请输入耗材名称', trigger: 'blur' }
  ],
  Category: [
    { required: true, message: '请选择分类', trigger: 'change' }
  ],
  Unit: [
    { required: true, message: '请输入单位', trigger: 'blur' }
  ],
  Manufacturer: [
    { required: true, message: '请输入生产厂家', trigger: 'blur' }
  ],
  MinStock: [
    { required: true, message: '请输入最小库存', trigger: 'blur' },
    { type: 'number', min: 0, message: '最小库存必须大于等于0', trigger: 'blur' },
    {
      validator: (rule, value, callback) => {
        if (value >= form.WarningStock) {
          callback(new Error('最小库存必须小于预警库存'))
        } else {
          callback()
        }
      },
      trigger: ['blur', 'change']
    }
  ],
  WarningStock: [
    { required: true, message: '请输入预警库存', trigger: 'blur' },
    { type: 'number', min: 0, message: '预警库存必须大于等于0', trigger: 'blur' },
    {
      validator: (rule, value, callback) => {
        if (value <= form.MinStock) {
          callback(new Error('预警库存必须大于最小库存'))
        } else if (value >= form.MaxStock) {
          callback(new Error('预警库存必须小于最大库存'))
        } else {
          callback()
        }
      },
      trigger: ['blur', 'change']
    }
  ],
  MaxStock: [
    { required: true, message: '请输入最大库存', trigger: 'blur' },
    { type: 'number', min: 0, message: '最大库存必须大于等于0', trigger: 'blur' },
    {
      validator: (rule, value, callback) => {
        if (value <= form.WarningStock) {
          callback(new Error('最大库存必须大于预警库存'))
        } else {
          callback()
        }
      },
      trigger: ['blur', 'change']
    }
  ]
}

const formRef = ref(null)

// 获取耗材列表
const getConsumableList = async () => {
  try {
    const response = await request.get('/api/basic-info/consumables', {
      params: {
        keyword: searchForm.name,
        category: searchForm.category
      }
    })
    // 过滤掉已删除的记录
    consumableList.value = (response || []).filter(item => item.Deleted !== 1)
    total.value = consumableList.value.length
  } catch (error) {
    console.error('获取耗材列表失败:', error)
    ElMessage.error('获取耗材列表失败')
  }
}

const handleSearch = () => {
  console.log('搜索条件:', searchForm)
  getConsumableList()
}

const resetForm = () => {
  searchForm.name = ''
  searchForm.category = ''
  getConsumableList()
}

const handleSizeChange = (size) => {
  pageSize.value = size
  getConsumableList()
}

const handleCurrentChange = (current) => {
  currentPage.value = current
  getConsumableList()
}

const handleAdd = () => {
  dialogType.value = 'add'
  // 重置表单
  Object.assign(form, {
    Id: '',
    Code: '',
    Name: '',
    Category: '',
    Specification: '',
    Unit: '',
    Manufacturer: '',
    MinStock: 0,
    MaxStock: 0,
    WarningStock: 0
  })
  dialogVisible.value = true
}

const handleEdit = (row) => {
  dialogType.value = 'edit'
  // 填充表单
  Object.assign(form, row)
  dialogVisible.value = true
}

const handleSubmit = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        if (dialogType.value === 'add') {
          // 对于新增操作，移除 Id 字段
          const { Id, ...addForm } = form
          await request.post('/api/basic-info/consumables', addForm)
          ElMessage.success('新增成功')
        } else {
          await request.put(`/api/basic-info/consumables/${form.Id}`, form)
          ElMessage.success('编辑成功')
        }
        dialogVisible.value = false
        getConsumableList()
      } catch (error) {
        console.error('提交失败:', error)
        ElMessage.error(error.message || (dialogType.value === 'add' ? '新增失败' : '编辑失败'))
      }
    }
  })
}

const handleDelete = (id) => {
  console.log('删除耗材，ID:', id)
  ElMessageBox.confirm('确定要删除此耗材吗？', '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        console.log('用户确认删除耗材，ID:', id)
        try {
          // 查找要删除的耗材
          const consumable = consumableList.value.find(c => c.Id === id)
          if (consumable) {
            // 设置Deleted为1
            const updateData = {
              ...consumable,
              Deleted: 1
            }
            await request.put(`/api/basic-info/consumables/${id}`, updateData)
            ElMessage.success('删除成功')
            getConsumableList()
          }
        } catch (error) {
          console.error('删除耗材失败:', error)
          ElMessage.error('删除耗材失败')
        }
      }).catch(() => {
        console.log('用户取消删除耗材')
      })
}

// 导出Excel
const exportToExcel = () => {
  if (consumableList.value.length === 0) {
    ElMessage.warning('没有数据可导出')
    return
  }
  
  // 准备导出数据，将分类转换为中文
  const exportData = consumableList.value.map(item => ({
    '耗材ID': item.Id,
    '耗材编码': item.Code,
    '耗材名称': item.Name,
    '分类': categoryMap[item.Category] || item.Category,
    '规格型号': item.Specification,
    '单位': item.Unit,
    '制造商': item.Manufacturer,
    '最小库存': item.MinStock,
    '最大库存': item.MaxStock,
    '预警库存': item.WarningStock
  }))
  
  // 创建工作簿和工作表
  const ws = XLSX.utils.json_to_sheet(exportData)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '耗材信息')
  
  // 导出文件
  const fileName = `耗材信息_${new Date().toISOString().split('T')[0]}.xlsx`
  XLSX.writeFile(wb, fileName)
  
  ElMessage.success('导出成功')
}

// 初始化
onMounted(() => {
  getConsumableList()
})
</script>

<style scoped>
.consumable-info-container {
  padding: 20px;
}
</style>