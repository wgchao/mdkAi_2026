<template>
  <div class="check-record-container">
    <h2>盘点记录管理</h2>
    <el-card>
      <el-form :inline="true" :model="searchForm" class="mb-4">
        <el-form-item label="计划名称">
          <el-input v-model="searchForm.planName" placeholder="请输入计划名称"></el-input>
        </el-form-item>
        <el-form-item label="盘点日期">
          <el-date-picker
            v-model="searchForm.checkDate"
            type="date"
            placeholder="选择盘点日期"
            style="width: 180px"
          ></el-date-picker>
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">查询</el-button>
          <el-button @click="resetForm">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="checkRecordList" style="width: 100%">
        <el-table-column prop="id" label="记录编号" width="120"></el-table-column>
        <el-table-column prop="planName" label="计划名称"></el-table-column>
        <el-table-column prop="checkDate" label="盘点日期" width="150"></el-table-column>
        <el-table-column prop="checker" label="盘点人" width="120"></el-table-column>
        <el-table-column prop="totalItems" label="盘点项数" width="100"></el-table-column>
        <el-table-column prop="differenceCount" label="差异数" width="100">
          <template #default="scope">
            <el-tag :type="scope.row.differenceCount > 0 ? 'warning' : 'success'">
              {{ scope.row.differenceCount }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="scope">
            <el-button size="small" type="primary">详情</el-button>
            <el-button size="small" type="success">导出</el-button>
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
  </div>
</template>

<script setup>
import { ref, reactive } from 'vue'

const searchForm = reactive({
  planName: '',
  checkDate: ''
})

const checkRecordList = ref([])
const currentPage = ref(1)
const pageSize = ref(10)
const total = ref(0)

const handleSearch = () => {
  // 模拟查询数据
  console.log('搜索条件:', searchForm)
}

const resetForm = () => {
  searchForm.planName = ''
  searchForm.checkDate = ''
}

const handleSizeChange = (size) => {
  pageSize.value = size
}

const handleCurrentChange = (current) => {
  currentPage.value = current
}

// 模拟数据
checkRecordList.value = [
  {
    id: 'CR001',
    planName: '2023年年度盘点',
    checkDate: '2023-12-31',
    checker: '李四',
    totalItems: 120,
    differenceCount: 5
  },
  {
    id: 'CR002',
    planName: '重点耗材盘点',
    checkDate: '2024-01-20',
    checker: '王五',
    totalItems: 50,
    differenceCount: 2
  },
  {
    id: 'CR003',
    planName: '2024年1月月度盘点',
    checkDate: '2024-01-31',
    checker: '张三',
    totalItems: 150,
    differenceCount: 0
  }
]

total.value = checkRecordList.value.length
</script>

<style scoped>
.check-record-container {
  padding: 20px;
}
</style>