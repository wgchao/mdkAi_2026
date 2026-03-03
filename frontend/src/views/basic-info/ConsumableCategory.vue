<template>
  <div class="consumable-info-container">
    <h2>耗材分类维护</h2>
    <el-card>
      <el-form :inline="true" :model="queryForm" class="mb-4">
        <el-form-item label="分类名称">
          <el-input v-model="queryForm.name" placeholder="请输入分类名称"></el-input>
        </el-form-item>
        <el-form-item label="分类编码">
          <el-input v-model="queryForm.code" placeholder="请输入分类编码"></el-input>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleQuery">查询</el-button>
          <el-button @click="resetQuery">重置</el-button>
          <el-button type="success" @click="exportToExcel">导出</el-button>
          <el-button type="primary" @click="handleAdd">新增分类</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="categoryList" style="width: 100%" @row-dblclick="handleEdit">
        <el-table-column prop="Code" label="分类编码" width="120"></el-table-column>
        <el-table-column prop="Name" label="分类名称" width="180"></el-table-column>
        <el-table-column label="层级" width="80">
          <template #default="scope">
            {{ scope.row.Level === 1 ? '一级分类' : scope.row.Level === 2 ? '二级分类' : scope.row.Level === 3 ? '三级分类' : scope.row.Level }}
          </template>
        </el-table-column>
        <el-table-column prop="Description" label="描述"></el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary" @click="handleEdit(scope.row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(scope.row.Id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
      <el-pagination
        v-model:current-page="pagination.currentPage"
        v-model:page-size="pagination.pageSize"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next, jumper"
        :total="pagination.total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
        class="mt-4"
      ></el-pagination>
    </el-card>
    
    <!-- 新增/编辑对话框 -->
    <el-dialog
      v-model="dialogVisible"
      :title="dialogType === 'add' ? '新增耗材分类' : '编辑耗材分类'"
      width="500px"
      :close-on-click-modal="false"
    >
      <el-form :model="form" :rules="rules" ref="formRef" label-width="100px">
        <el-form-item label="分类编码" prop="Code">
          <el-input v-model="form.Code" placeholder="请输入分类编码"></el-input>
        </el-form-item>
        <el-form-item label="分类名称" prop="Name">
          <el-input v-model="form.Name" placeholder="请输入分类名称"></el-input>
        </el-form-item>
        <el-form-item label="层级" prop="Level">
          <el-select v-model="form.Level" placeholder="请选择层级">
            <el-option label="一级分类" value="1"></el-option>
            <el-option label="二级分类" value="2"></el-option>
            <el-option label="三级分类" value="3"></el-option>
          </el-select>
        </el-form-item>
        <el-form-item label="描述">
          <el-input v-model="form.Description" type="textarea" placeholder="请输入描述"></el-input>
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

// 查询表单
const queryForm = reactive({
  name: '',
  code: ''
})

// 分类列表
const categoryList = ref([])

// 分页信息
const pagination = reactive({
  currentPage: 1,
  pageSize: 10,
  total: 0
})

// 弹窗状态
const dialogVisible = ref(false)
const dialogType = ref('add')

// 表单数据
const form = reactive({
  Id: '',
  Code: '',
  Name: '',
  Level: '1',
  Description: ''
})

// 表单验证规则
const rules = {
  Code: [
    { required: true, message: '请输入分类编码', trigger: 'blur' }
  ],
  Name: [
    { required: true, message: '请输入分类名称', trigger: 'blur' }
  ],
  Level: [
    { required: true, message: '请选择层级', trigger: 'change' }
  ]
}

const formRef = ref(null)

// 获取分类列表
const getCategoryList = async () => {
  try {
    // 合并名称和编码作为搜索关键词
    const keyword = queryForm.name || queryForm.code
    const response = await request.get('/api/basic-info/consumable-categories', {
      params: {
        keyword: keyword
      }
    })
    console.log('获取分类列表响应:', response)
    // 过滤掉已删除的记录
    categoryList.value = (response || []).filter(item => item.Deleted !== 1)
    pagination.total = categoryList.value.length
  } catch (error) {
    console.error('获取分类列表失败:', error)
    ElMessage.error('获取分类列表失败')
  }
}

// 新增
const handleAdd = () => {
  dialogType.value = 'add'
  // 重置表单
  Object.assign(form, {
    Id: '',
    Code: '',
    Name: '',
    Level: '1',
    Description: ''
  })
  dialogVisible.value = true
}

// 编辑
const handleEdit = (row) => {
  dialogType.value = 'edit'
  // 填充表单，确保Level为字符串类型
  Object.assign(form, {
    ...row,
    Level: row.Level.toString()
  })
  dialogVisible.value = true
}

// 删除
const handleDelete = (id) => {
  console.log('开始删除分类，ID:', id)
  ElMessageBox.confirm('确定要删除此分类吗？', '警告', {
        confirmButtonText: '确定',
        cancelButtonText: '取消',
        type: 'warning'
      }).then(async () => {
        console.log('用户确认删除分类，ID:', id)
        try {
          // 查找要删除的分类
          const category = categoryList.value.find(c => c.Id === id)
          if (category) {
            // 设置Deleted为1
            const updateData = {
              ...category,
              Deleted: 1
            }
            await request.put(`/api/basic-info/consumable-categories/${id}`, updateData)
            console.log('删除请求成功')
            ElMessage.success('删除成功')
            getCategoryList()
          }
        } catch (error) {
          console.error('删除分类失败:', error)
          ElMessage.error('删除分类失败')
        }
      }).catch(() => {
        console.log('用户取消删除分类')
        // 取消删除
      })
}

// 提交表单
const handleSubmit = async () => {
  if (!formRef.value) return
  
  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        // 转换 Level 为数字类型
        const submitForm = {
          ...form,
          Level: parseInt(form.Level)
        }
        
        // 对于新增操作，移除 Id 字段
        if (dialogType.value === 'add') {
          const { Id, ...addForm } = submitForm
          await request.post('/api/basic-info/consumable-categories', addForm)
          ElMessage.success('新增成功')
        } else {
          await request.put(`/api/basic-info/consumable-categories/${form.Id}`, submitForm)
          ElMessage.success('编辑成功')
        }
        dialogVisible.value = false
        getCategoryList()
      } catch (error) {
        console.error('提交失败:', error)
        ElMessage.error(error.message || (dialogType.value === 'add' ? '新增失败' : '编辑失败'))
      }
    }
  })
}

// 查询
const handleQuery = () => {
  pagination.currentPage = 1
  getCategoryList()
}

// 重置查询
const resetQuery = () => {
  Object.assign(queryForm, {
    name: '',
    code: ''
  })
  getCategoryList()
}

// 分页处理
const handleSizeChange = (size) => {
  pagination.pageSize = size
  getCategoryList()
}

const handleCurrentChange = (current) => {
  pagination.currentPage = current
  getCategoryList()
}

// 导出Excel
const exportToExcel = () => {
  if (categoryList.value.length === 0) {
    ElMessage.warning('没有数据可导出')
    return
  }
  
  // 准备导出数据，将层级转换为中文
  const exportData = categoryList.value.map(item => ({
    '分类ID': item.Id,
    '分类编码': item.Code,
    '分类名称': item.Name,
    '层级': item.Level === 1 ? '一级分类' : item.Level === 2 ? '二级分类' : item.Level === 3 ? '三级分类' : item.Level,
    '描述': item.Description || ''
  }))
  
  // 创建工作簿和工作表
  const ws = XLSX.utils.json_to_sheet(exportData)
  const wb = XLSX.utils.book_new()
  XLSX.utils.book_append_sheet(wb, ws, '耗材分类')
  
  // 导出文件
  const fileName = `耗材分类_${new Date().toISOString().split('T')[0]}.xlsx`
  XLSX.writeFile(wb, fileName)
  
  ElMessage.success('导出成功')
}

// 初始化
onMounted(() => {
  getCategoryList()
})
</script>

<style scoped>
.consumable-info-container {
  padding: 20px;
}
</style>